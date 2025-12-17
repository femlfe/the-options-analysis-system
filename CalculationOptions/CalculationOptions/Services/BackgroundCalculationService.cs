using CalculationOptions.Classes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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
                calculations.CalculateResults();
            }

            await Task.Delay(TimeSpan.FromMinutes(interval), stoppingToken);
        }
    }
}