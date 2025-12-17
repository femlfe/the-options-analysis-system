using CalculationOptions.Interfaces;
using CalculationOptions.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalculationOptions.Services
{
    /// <summary>
    /// Класс для работы с базой данных для записи результатов
    /// </summary>
    internal class ResultService : IResultService
    {
        protected readonly OptionResultsContext _contextResult;

        public ResultService(OptionResultsContext context)
        {
            _contextResult = context;
        }

        /// <summary>
        /// Добавление результата в таблицу
        /// </summary>
        /// <param name="result">результат</param>
        /// <returns>успешность сохранения</returns>
        public bool AddResult(Result result)
        {
            _contextResult.Add(result);
            return SaveDb();
        }

        /// <summary>
        /// Сохранение базы данных
        /// </summary>
        private bool SaveDb()
        {
            var saved = _contextResult.SaveChanges();
            return saved > 0;
        }
    }
}
