using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CalculationOptions.Models.PrimaryData;

[Table("Option")]
public partial class Option
{
    [Key]
    public long OptionId { get; set; }

    public long OptionCallId { get; set; }

    public long OptionPutId { get; set; }

    public double Strike { get; set; }

    public double OptionCallPrice { get; set; }

    public double OptionPutPrice { get; set; }

    [Column("ATMPosition")]
    public long Atmposition { get; set; }

    [Column("PredefinedIVForCall")]
    public double PredefinedIvforCall { get; set; }

    [Column("PredefinedIVForPut")]
    public double PredefinedIvforPut { get; set; }

    public double ExpectedDividendYield { get; set; }

    public double EstimatedAssetValue { get; set; }

    public double CallBid { get; set; }

    public double CallAsk { get; set; }

    public double PutBid { get; set; }

    public double PutAsk { get; set; }

    public int QuarterlyOptionFlag { get; set; }

    public long ActiveId { get; set; }

    public double RiskFreeRate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime ExpirationDate { get; set; }

    [ForeignKey("ActiveId")]
    [InverseProperty("Options")]
    public virtual Active Active { get; set; } = null!;
}
