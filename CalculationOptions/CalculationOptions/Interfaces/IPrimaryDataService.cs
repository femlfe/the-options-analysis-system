using CalculationOptions.Models.PrimaryData;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalculationOptions.Interfaces
{
    /// <summary>
    /// Интерфейс для работы с исходной базой данных
    /// </summary>
    internal interface IPrimaryDataService
    {
        List<Active> GetActives();
        List<Option> GetActiveOptions(long activeId);
    }
}
