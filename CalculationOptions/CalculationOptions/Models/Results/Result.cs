using System;
using System.Collections.Generic;

namespace CalculationOptions.Models.Results;

public partial class Result
{
    public long ResultId { get; set; }

    public string OptionId { get; set; } = null!;

    public DateTime FixationDate { get; set; }

    public double OptionPrice { get; set; }

    public bool OptionType { get; set; }

    public double Delta { get; set; }

    public double Gamma { get; set; }

    public double Theta { get; set; }

    public double Vega { get; set; }

    public double Rho { get; set; }

    public double AssetPrice { get; set; }
}
