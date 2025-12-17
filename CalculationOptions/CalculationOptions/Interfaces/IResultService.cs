using CalculationOptions.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalculationOptions.Interfaces
{
    /// <summary>
    /// Интерфейс для работы с базой данных для записи результатов
    /// </summary>
    internal interface IResultService
    {
        bool AddResult(Result result);
    }
}
