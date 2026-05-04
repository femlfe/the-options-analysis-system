using CalculationOptions.Classes;
using CalculationOptions.Interfaces;
using CalculationOptions.Models.PrimaryData;
using CalculationOptions.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;
using Serilog;
using CalculationOptions.Models.Results;

namespace CalculationConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Запуск фоновой службы расчёта опционов...");

            var hostBuilder = Host.CreateDefaultBuilder(args)
                .UseSerilog((hostingContext, loggerConfiguration) =>
                {
                    loggerConfiguration.ReadFrom.Configuration(hostingContext.Configuration);
                })
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    config.SetBasePath(Directory.GetCurrentDirectory());
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((hostingContext, services) =>
                {
                    var configuration = hostingContext.Configuration;

                    string primaryConn = configuration.GetConnectionString("PrimaryDataConnection");
                    string resultsConn = configuration.GetConnectionString("ResultsConnection");

                    services.AddDbContext<TestFinancialAssetsDbContext>(options =>
                        options.UseSqlServer(primaryConn));

                    services.AddDbContext<OptionResultsContext>(options =>
                        options.UseSqlServer(resultsConn));

                    services.AddScoped<IPrimaryDataService, PrimaryDataService>();
                    services.AddScoped<IResultService, ResultService>();
                    services.AddScoped<Calculations>();

                    services.AddHostedService<CalculationBackgroundService>();

                    Console.WriteLine("Сервисы сконфигурированы успешно");
                });

            var host = hostBuilder.Build();
            host.Run();

            Console.WriteLine("Служба корректно остановлена");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ФАТАЛЬНАЯ ОШИБКА: {ex.Message}");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}