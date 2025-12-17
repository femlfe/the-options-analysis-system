using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CalculationOptions.Models.PrimaryData;

[Table("Active")]
public partial class Active
{
    [Key]
    public long ActiveId { get; set; }

    public int Region { get; set; }

    public double Price { get; set; }

    public double VolumeOfDividends { get; set; }

    public int CalendarFrequency { get; set; }

    public double ProfitabilityOfDividends { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string TypeOfActive { get; set; } = null!;

    [StringLength(15)]
    [Unicode(false)]
    public string ActiveStyle { get; set; } = null!;

    [StringLength(25)]
    [Unicode(false)]
    public string ActiveCurrency { get; set; } = null!;

    [InverseProperty("Active")]
    public virtual ICollection<Option> Options { get; set; } = new List<Option>();
}
