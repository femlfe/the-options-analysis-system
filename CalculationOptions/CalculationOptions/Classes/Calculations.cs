using CalculationOptions.Interfaces;
using CalculationOptions.Models.PrimaryData;
using CalculationOptions.Models.Results;
using CalculationOptions.Services;
using CRR_Model.Classes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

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

        /// <summary>
        /// Метод для расчета и записи результатов в базу данных
        /// </summary>
        public void CalculateResults()
        {
            _logger.LogInformation("Начало вычислений");

            try
            {
                List<Active> actives = _primaryDataService.GetActives();
                _logger.LogDebug($"Было получено {actives.Count()} активов");

                foreach (Active active in actives)
                {
                    List<Option> options = _primaryDataService.GetActiveOptions(active.ActiveId);
                    _logger.LogDebug($"Было получено {options.Count()} опционов для актива {active.ActiveId}");

                    foreach (Option option in options)
                    {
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
                            resultCall.OptionPrice = CRR.AmericanCallOption(optionCall);
                            resultPut.OptionPrice = CRR.AmericanPutOption(optionPut);

                            var greeksCall = CRR.GetGreeks(optionCall, true, false);
                            var greeksPut = CRR.GetGreeks(optionCall, false, false);

                            resultCall.Delta = greeksCall.delta;
                            resultCall.Gamma = greeksCall.gamma;
                            resultCall.Theta = greeksCall.theta;
                            resultCall.Vega = greeksCall.vega;
                            resultCall.Rho = greeksCall.rho;

                            resultPut.Delta = greeksPut.delta;
                            resultPut.Gamma = greeksPut.gamma;
                            resultPut.Theta = greeksPut.theta;
                            resultPut.Vega = greeksPut.vega;
                            resultPut.Rho = greeksPut.rho;

                        }
                        else
                        {
                            resultCall.OptionPrice = CRR.EuropeanCallOption(optionCall);
                            resultPut.OptionPrice = CRR.AmericanPutOption(optionPut);

                            var greeksCall = CRR.GetGreeks(optionCall, true, true);
                            var greeksPut = CRR.GetGreeks(optionCall, false, true);

                            resultCall.Delta = greeksCall.delta;
                            resultCall.Gamma = greeksCall.gamma;
                            resultCall.Theta = greeksCall.theta;
                            resultCall.Vega = greeksCall.vega;
                            resultCall.Rho = greeksCall.rho;

                            resultPut.Delta = greeksPut.delta;
                            resultPut.Gamma = greeksPut.gamma;
                            resultPut.Theta = greeksPut.theta;
                            resultPut.Vega = greeksPut.vega;
                            resultPut.Rho = greeksPut.rho;
                        }

                        resultCall.FixationDate = DateTime.Now;
                        resultPut.FixationDate = DateTime.Now;

                        resultCall.OptionId = option.OptionId.ToString();
                        resultPut.OptionId = option.OptionId.ToString();

                        resultCall.AssetPrice = active.Price;
                        resultPut.AssetPrice = active.Price;

                        if (_resultService.AddResult(resultCall) && _resultService.AddResult(resultPut))
                            _logger.LogInformation($"Расчет для опциона {option.OptionId} был успешно занесен в базу данных");
                        else
                            _logger.LogError($"Расчет для онпциона  {option.OptionId} не был занесен в базу данных");

                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("При проведении расчетов возникла ошибка: " + ex.ToString());
            }


        }
    }
}
