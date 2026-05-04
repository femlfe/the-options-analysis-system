using System;
using System.Collections.Generic;

namespace CalculationOptions.Models.PrimaryData;

public partial class Active
{
    public long ActiveId { get; set; }

    public int Region { get; set; }

    public double Price { get; set; }

    public double VolumeOfDividends { get; set; }

    public int CalendarFrequency { get; set; }

    public double ProfitabilityOfDividends { get; set; }

    public string TypeOfActive { get; set; } = null!;

    public string ActiveStyle { get; set; } = null!;

    public string ActiveCurrency { get; set; } = null!;

    public virtual ICollection<Option> Options { get; set; } = new List<Option>();
}
