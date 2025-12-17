using CalculationOptions.Interfaces;
using CalculationOptions.Models.PrimaryData;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace CalculationOptions.Services
{

    /// <summary>
    /// Класс для работы с исходной базой данных
    /// </summary>
    internal class PrimaryDataService : IPrimaryDataService
    {
        protected readonly TestFinancialAssetsDbContext _context;

        public PrimaryDataService(TestFinancialAssetsDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Полуение всех активов из базы данных
        /// </summary>
        /// <returns>Список опционов</returns>
        public List<Active> GetActives()
        {
            List<Active> actives = _context.Actives.ToList();

            return actives;
        }

        /// <summary>
        /// Полуение всех опционов из базы данных
        /// </summary>
        /// <param name="activeId"></param>
        /// <returns>Список опционов</returns>
        public List<Option> GetActiveOptions(long activeId)
        {
            List<Option> options = _context.Options.Where(option => option.ActiveId == activeId).ToList();

            return options;
        }
    }
}
