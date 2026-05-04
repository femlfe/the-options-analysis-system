using CalculationOptions.Interfaces;
using CalculationOptions.Models.PrimaryData;
using CalculationOptions.Models.Results;
using CalculationOptions.Services;
using CRR_Model.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics; 
using System.Text;

using System.Threading.Tasks;  // для параллельных операций

namespace CalculationOptions.Classes
{
    /// <summary>
    /// Класс для расчетов цены опционов
    /// </summary>
    internal class Calculations
    {
        private readonly ILogger<CalculationBackgroundService> _logger;
        protected readonly TestFinancialAssetsDbContext _contextPrimaryData;
        protected readonly OptionResultsContext _contextResult;
        private readonly IPrimaryDataService _primaryDataService;
        private readonly IResultService _resultService;

        public Calculations(ILogger<CalculationBackgroundService> logger, TestFinancialAssetsDbContext contextPrimaryData, OptionResultsContext contextResult,
           IPrimaryDataService primaryDataService, IResultService resultService)
        {
            _logger = logger;
            _contextPrimaryData = contextPrimaryData;
            _contextResult = contextResult;
            _primaryDataService = primaryDataService;
            _resultService = resultService;
        }

        public void CalculateResultsParallel()
        {
            var totalStopwatch = Stopwatch.StartNew();

            _logger.LogInformation("------------------------------------------------------------------");
            _logger.LogInformation(" НАЧАЛО ВЫЧИСЛЕНИЙ");
            _logger.LogInformation("------------------------------------------------------------------");

            try
            {
                List<Active> actives = _primaryDataService.GetActives();
                _logger.LogDebug($"Было получено {actives.Count()} активов");

                int totalOptionsProcessed = 0;
                int successfulOptions = 0;
                int failedOptions = 0;

                var activeOptionsDict = new Dictionary<int, List<Option>>();
                foreach (var active in actives)
                {
                    activeOptionsDict[(int)active.ActiveId] = _primaryDataService.GetActiveOptions(active.ActiveId);
                }

                Parallel.ForEach(actives, active =>
                {
                    var options = activeOptionsDict[(int)active.ActiveId];  
                    _logger.LogDebug($"Было получено {options.Count()} опционов для актива {active.ActiveId}");

                    foreach (Option option in options)
                    {
                        totalOptionsProcessed++;

                        //call
                        OptionObject optionCall = new OptionObject(active.Price, option.Strike, option.ExpirationDate,
                            option.PredefinedIvforCall, option.RiskFreeRate, option.ExpectedDividendYield);

                        //put
                        OptionObject optionPut = new OptionObject(active.Price, option.Strike, option.ExpirationDate,
                            option.PredefinedIvforPut, option.RiskFreeRate, option.ExpectedDividendYield);

                        Result resultCall = new Result();
                        Result resultPut = new Result();

                        resultCall.OptionType = true;
                        resultPut.OptionType = false;

                        if (active.ActiveStyle == "American")
                        {
                            resultCall.OptionPrice = SafeRound(CRR.AmericanCallOption(optionCall), "OptionPrice CALL");
                            resultPut.OptionPrice = SafeRound(CRR.AmericanPutOption(optionPut), "OptionPrice PUT");

                            var greeksCall = CRR.GetGreeks(optionCall, true, false);
                            var greeksPut = CRR.GetGreeks(optionPut, false, false);

                            resultCall.Delta = SafeRound(greeksCall.delta, "Delta CALL");
                            resultCall.Gamma = SafeRound(greeksCall.gamma, "Gamma CALL");
                            resultCall.Theta = SafeRound(greeksCall.theta, "Theta CALL");
                            resultCall.Vega = SafeRound(greeksCall.vega, "Vega CALL");
                            resultCall.Rho = SafeRound(greeksCall.rho, "Rho CALL");

                            resultPut.Delta = SafeRound(greeksPut.delta, "Delta PUT");
                            resultPut.Gamma = SafeRound(greeksPut.gamma, "Gamma PUT");
                            resultPut.Theta = SafeRound(greeksPut.theta, "Theta PUT");
                            resultPut.Vega = SafeRound(greeksPut.vega, "Vega PUT");
                            resultPut.Rho = SafeRound(greeksPut.rho, "Rho PUT");
                        }
                        else
                        {
                            resultCall.OptionPrice = SafeRound(CRR.EuropeanCallOption(optionCall), "OptionPrice CALL");
                            resultPut.OptionPrice = SafeRound(CRR.AmericanPutOption(optionPut), "OptionPrice PUT");

                            var greeksCall = CRR.GetGreeks(optionCall, true, true);
                            var greeksPut = CRR.GetGreeks(optionPut, false, true);

                            resultCall.Delta = SafeRound(greeksCall.delta, "Delta CALL");
                            resultCall.Gamma = SafeRound(greeksCall.gamma, "Gamma CALL");
                            resultCall.Theta = SafeRound(greeksCall.theta, "Theta CALL");
                            resultCall.Vega = SafeRound(greeksCall.vega, "Vega CALL");
                            resultCall.Rho = SafeRound(greeksCall.rho, "Rho CALL");

                            resultPut.Delta = SafeRound(greeksPut.delta, "Delta PUT");
                            resultPut.Gamma = SafeRound(greeksPut.gamma, "Gamma PUT");
                            resultPut.Theta = SafeRound(greeksPut.theta, "Theta PUT");
                            resultPut.Vega = SafeRound(greeksPut.vega, "Vega PUT");
                            resultPut.Rho = SafeRound(greeksPut.rho, "Rho PUT");
                        }

                        resultCall.FixationDate = DateTime.Now;
                        resultPut.FixationDate = DateTime.Now;

                        resultCall.OptionId = option.OptionCallId.ToString();
                        resultPut.OptionId = option.OptionPutId.ToString();

                        resultCall.AssetPrice = SafeRound(active.Price, "AssetPrice CALL");
                        resultPut.AssetPrice = SafeRound(active.Price, "AssetPrice PUT");

                        if (_resultService.AddResult(resultCall) && _resultService.AddResult(resultPut))
                        {
                            successfulOptions += 2;
                            _logger.LogInformation($"Расчет для опциона {option.OptionId} был успешно занесен в базу данных");
                        }
                        else
                        {
                            failedOptions += 2;
                            _logger.LogError($"Расчет для опциона {option.OptionId} не был занесен в базу данных");
                        }
                    }
                });

                // ОСТАНОВКА ЗАМЕРА ВРЕМЕНИ
                totalStopwatch.Stop();

                // ВЫВОД ИТОГОВОЙ СТАТИСТИКИ
                _logger.LogInformation("------------------------------------------------------------------");
                _logger.LogInformation(" ВЫЧИСЛЕНИЯ УСПЕШНО ЗАВЕРШЕНЫ");
                _logger.LogInformation("------------------------------------------------------------------");
                _logger.LogInformation(" СТАТИСТИКА ВЫПОЛНЕНИЯ:");
                _logger.LogInformation("   • Всего опционов обработано: {TotalOptions}", totalOptionsProcessed * 2);
                _logger.LogInformation("   • Успешно записано: {Successful}", successfulOptions);
                _logger.LogInformation("   • С ошибками: {Failed}", failedOptions);
                _logger.LogInformation("------------------------------------------------------------------");
                _logger.LogInformation(" ОБЩЕЕ ВРЕМЯ ВЫПОЛНЕНИЯ:");
                _logger.LogInformation("   • {ElapsedMs:F2} миллисекунд", totalStopwatch.Elapsed.TotalMilliseconds);
                _logger.LogInformation("   • {ElapsedSec:F3} секунд", totalStopwatch.Elapsed.TotalSeconds);
                _logger.LogInformation("   • {ElapsedMin:F2} минут", totalStopwatch.Elapsed.TotalMinutes);
                _logger.LogInformation("------------------------------------------------------------------");

                // Среднее время на один опцион (для анализа производительности)
                double avgTimePerOption = totalStopwatch.Elapsed.TotalMilliseconds / (totalOptionsProcessed * 2);
                _logger.LogInformation(" ПРОИЗВОДИТЕЛЬНОСТЬ:");
                _logger.LogInformation("   • Среднее время на один опцион: {AvgTime:F2} мс", avgTimePerOption);
                _logger.LogInformation("   • Пропускная способность: {Throughput:F2} опционов/сек", 1000 / avgTimePerOption);
                _logger.LogInformation("------------------------------------------------------------------");
            }
            catch (Exception ex)
            {
                totalStopwatch.Stop();
                _logger.LogError("═══════════════════════════════════════════════════════════════════");
                _logger.LogError(ex, "❌ ПРИ ПРОВЕДЕНИИ РАСЧЕТОВ ВОЗНИКЛА ОШИБКА");
                _logger.LogError($"⏱️  Время до ошибки: {totalStopwatch.Elapsed.TotalMilliseconds:F2} мс ({totalStopwatch.Elapsed.TotalSeconds:F3} сек)");
                _logger.LogError("═══════════════════════════════════════════════════════════════════");
            }
        }


        /// <summary>
        /// Метод для расчета и записи результатов в базу данных
        /// </summary>
        public void CalculateResults()
        {
            var totalStopwatch = Stopwatch.StartNew();

            _logger.LogInformation("═══════════════════════════════════════════════════════════════════");
            _logger.LogInformation(" НАЧАЛО ВЫЧИСЛЕНИЙ");
            _logger.LogInformation("═══════════════════════════════════════════════════════════════════");

            try
            {
                List<Active> actives = _primaryDataService.GetActives();
                _logger.LogDebug($"Было получено {actives.Count()} активов");

                int totalOptionsProcessed = 0;
                int successfulOptions = 0;
                int failedOptions = 0;

                foreach (Active active in actives)
                {
                    List<Option> options = _primaryDataService.GetActiveOptions(active.ActiveId);
                    _logger.LogDebug($"Было получено {options.Count()} опционов для актива {active.ActiveId}");

                    foreach (Option option in options)
                    {
                        totalOptionsProcessed++;

                        //call
                        OptionObject optionCall = new OptionObject(active.Price, option.Strike, option.ExpirationDate,
                            option.PredefinedIvforCall, option.RiskFreeRate, option.ExpectedDividendYield);

                        //put
                        OptionObject optionPut = new OptionObject(active.Price, option.Strike, option.ExpirationDate,
                            option.PredefinedIvforPut, option.RiskFreeRate, option.ExpectedDividendYield);

                        Result resultCall = new Result();
                        Result resultPut = new Result();

                        resultCall.OptionType = true;
                        resultPut.OptionType = false;

                        if (active.ActiveStyle == "American")
                        {
                            resultCall.OptionPrice = SafeRound(CRR.AmericanCallOption(optionCall), "OptionPrice CALL");
                            resultPut.OptionPrice = SafeRound(CRR.AmericanPutOption(optionPut), "OptionPrice PUT");

                            var greeksCall = CRR.GetGreeks(optionCall, true, false);
                            var greeksPut = CRR.GetGreeks(optionPut, false, false);

                            resultCall.Delta = SafeRound(greeksCall.delta, "Delta CALL");
                            resultCall.Gamma = SafeRound(greeksCall.gamma, "Gamma CALL");
                            resultCall.Theta = SafeRound(greeksCall.theta, "Theta CALL");
                            resultCall.Vega = SafeRound(greeksCall.vega, "Vega CALL");
                            resultCall.Rho = SafeRound(greeksCall.rho, "Rho CALL");

                            resultPut.Delta = SafeRound(greeksPut.delta, "Delta PUT");
                            resultPut.Gamma = SafeRound(greeksPut.gamma, "Gamma PUT");
                            resultPut.Theta = SafeRound(greeksPut.theta, "Theta PUT");
                            resultPut.Vega = SafeRound(greeksPut.vega, "Vega PUT");
                            resultPut.Rho = SafeRound(greeksPut.rho, "Rho PUT");
                        }
                        else
                        {
                            resultCall.OptionPrice = SafeRound(CRR.EuropeanCallOption(optionCall), "OptionPrice CALL");
                            resultPut.OptionPrice = SafeRound(CRR.AmericanPutOption(optionPut), "OptionPrice PUT");

                            var greeksCall = CRR.GetGreeks(optionCall, true, true);
                            var greeksPut = CRR.GetGreeks(optionPut, false, true);

                            resultCall.Delta = SafeRound(greeksCall.delta, "Delta CALL");
                            resultCall.Gamma = SafeRound(greeksCall.gamma, "Gamma CALL");
                            resultCall.Theta = SafeRound(greeksCall.theta, "Theta CALL");
                            resultCall.Vega = SafeRound(greeksCall.vega, "Vega CALL");
                            resultCall.Rho = SafeRound(greeksCall.rho, "Rho CALL");

                            resultPut.Delta = SafeRound(greeksPut.delta, "Delta PUT");
                            resultPut.Gamma = SafeRound(greeksPut.gamma, "Gamma PUT");
                            resultPut.Theta = SafeRound(greeksPut.theta, "Theta PUT");
                            resultPut.Vega = SafeRound(greeksPut.vega, "Vega PUT");
                            resultPut.Rho = SafeRound(greeksPut.rho, "Rho PUT");
                        }

                        resultCall.FixationDate = DateTime.Now;
                        resultPut.FixationDate = DateTime.Now;

                        resultCall.OptionId = option.OptionCallId.ToString();
                        resultPut.OptionId = option.OptionPutId.ToString();

                        resultCall.AssetPrice = SafeRound(active.Price, "AssetPrice CALL");
                        resultPut.AssetPrice = SafeRound(active.Price, "AssetPrice PUT");

                        if (_resultService.AddResult(resultCall) && _resultService.AddResult(resultPut))
                        {
                            successfulOptions += 2;
                            _logger.LogInformation($"Расчет для опциона {option.OptionId} был успешно занесен в базу данных");
                        }
                        else
                        {
                            failedOptions += 2;
                            _logger.LogError($"Расчет для опциона {option.OptionId} не был занесен в базу данных");
                        }
                    }
                }

                // ОСТАНОВКА ЗАМЕРА ВРЕМЕНИ
                totalStopwatch.Stop();

                // ВЫВОД ИТОГОВОЙ СТАТИСТИКИ
                _logger.LogInformation("═══════════════════════════════════════════════════════════════════");
                _logger.LogInformation(" ВЫЧИСЛЕНИЯ УСПЕШНО ЗАВЕРШЕНЫ");
                _logger.LogInformation("═══════════════════════════════════════════════════════════════════");
                _logger.LogInformation(" СТАТИСТИКА ВЫПОЛНЕНИЯ:");
                _logger.LogInformation("   • Всего опционов обработано: {TotalOptions}", totalOptionsProcessed * 2);
                _logger.LogInformation("   • Успешно записано: {Successful}", successfulOptions);
                _logger.LogInformation("   • С ошибками: {Failed}", failedOptions);
                _logger.LogInformation("═══════════════════════════════════════════════════════════════════");
                _logger.LogInformation(" ОБЩЕЕ ВРЕМЯ ВЫПОЛНЕНИЯ:");
                _logger.LogInformation("   • {ElapsedMs:F2} миллисекунд", totalStopwatch.Elapsed.TotalMilliseconds);
                _logger.LogInformation("   • {ElapsedSec:F3} секунд", totalStopwatch.Elapsed.TotalSeconds);
                _logger.LogInformation("   • {ElapsedMin:F2} минут", totalStopwatch.Elapsed.TotalMinutes);
                _logger.LogInformation("═══════════════════════════════════════════════════════════════════");

                // Среднее время на один опцион (для анализа производительности)
                double avgTimePerOption = totalStopwatch.Elapsed.TotalMilliseconds / (totalOptionsProcessed * 2);
                _logger.LogInformation(" ПРОИЗВОДИТЕЛЬНОСТЬ:");
                _logger.LogInformation("   • Среднее время на один опцион: {AvgTime:F2} мс", avgTimePerOption);
                _logger.LogInformation("   • Пропускная способность: {Throughput:F2} опционов/сек", 1000 / avgTimePerOption);
                _logger.LogInformation("═══════════════════════════════════════════════════════════════════");
            }
            catch (Exception ex)
            {
                totalStopwatch.Stop();
                _logger.LogError("═══════════════════════════════════════════════════════════════════");
                _logger.LogError(ex, "❌ ПРИ ПРОВЕДЕНИИ РАСЧЕТОВ ВОЗНИКЛА ОШИБКА");
                _logger.LogError($"⏱️  Время до ошибки: {totalStopwatch.Elapsed.TotalMilliseconds:F2} мс ({totalStopwatch.Elapsed.TotalSeconds:F3} сек)");
                _logger.LogError("═══════════════════════════════════════════════════════════════════");
            }
        }

        /// <summary>
        /// Безопасное округление с проверкой на NaN и Infinity
        /// </summary>
        private double SafeRound(double value, string fieldName)
        {
            if (double.IsNaN(value))
            {
                _logger.LogWarning($"Обнаружен NaN в поле {fieldName}. Заменяю на 0.");
                return 0.0;
            }

            if (double.IsInfinity(value))
            {
                _logger.LogWarning($"Обнаружена бесконечность в поле {fieldName}. Заменяю на 0.");
                return 0.0;
            }

            if (Math.Abs(value) > 1e10)
            {
                _logger.LogWarning($"Слишком большое значение в поле {fieldName}: {value}. Ограничиваю.");
                return Math.Sign(value) * 1e10;
            }

            if (Math.Abs(value) < 1e-10 && value != 0)
            {
                _logger.LogDebug($"Очень маленькое значение в поле {fieldName}: {value}");
            }

            return Math.Round(value, 6, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Логирование сырых значений греков для диагностики
        /// </summary>
        private void LogRawGreeks(string optionType,
            (double delta, double gamma, double theta, double vega, double rho) greeks,
            int optionId)
        {
            _logger.LogDebug($"Сырые значения греков {optionType} для OptionId {optionId}:");
            _logger.LogDebug($"  Delta: {greeks.delta}");
            _logger.LogDebug($"  Gamma: {greeks.gamma}");
            _logger.LogDebug($"  Theta: {greeks.theta}");
            _logger.LogDebug($"  Vega: {greeks.vega}");
            _logger.LogDebug($"  Rho: {greeks.rho}");
        }

        private void SetGreeksWithValidation(Result result,
            (double delta, double gamma, double theta, double vega, double rho) greeks,
            string prefix)
        {
            result.Delta = SafeRound(greeks.delta, $"{prefix} Delta");
            result.Gamma = SafeRound(greeks.gamma, $"{prefix} Gamma");
            result.Theta = SafeRound(greeks.theta, $"{prefix} Theta");
            result.Vega = SafeRound(greeks.vega, $"{prefix} Vega");
            result.Rho = SafeRound(greeks.rho, $"{prefix} Rho");
        }
    }
}