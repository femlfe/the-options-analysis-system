using CalculationOptions.Classes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Diagnostics;
using Microsoft.Extensions.Logging;

/// <summary>
/// Класс для фоновой работы приложения
/// </summary>
public class CalculationBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public CalculationBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    /// <summary>
    /// Метод запуска автономной работы приложения с интервалом в 1 минуту
    /// </summary>
    /// <param name="stoppingToken"></param>
    /// <returns></returns>


protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    int interval = 1;

    while (!stoppingToken.IsCancellationRequested)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            var calculations = scope.ServiceProvider.GetRequiredService<Calculations>();
            var logger = scope.ServiceProvider.GetService<ILogger<CalculationBackgroundService>>();

            // Замер времени выполнения
            var stopwatch = Stopwatch.StartNew();

            try
            {
                    //calculations.CalculateResults();
                    calculations.CalculateResultsParallel();

                    stopwatch.Stop();

                var elapsedTime = stopwatch.Elapsed;
                var message = $"Вычисление выполнено за {elapsedTime.TotalMilliseconds:F2} мс " +
                             $"({elapsedTime.TotalSeconds:F3} сек)";

                // Логирование результата
                if (logger != null)
                {
                    logger.LogInformation(message);
                }
                else
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger?.LogError(ex, $"Ошибка при выполнении вычислений через {stopwatch.Elapsed.TotalMilliseconds:F2} мс");
                throw;
            }
        }

        await Task.Delay(TimeSpan.FromMinutes(interval), stoppingToken);
    }
}
}