using System;
using System.Collections.Generic;

namespace CalculationOptions.Models.PrimaryData;

public partial class Option
{
    public long OptionId { get; set; }

    public string OptionCallId { get; set; } = null!;

    public string OptionPutId { get; set; } = null!;

    public double Strike { get; set; }

    public double OptionCallPrice { get; set; }

    public double OptionPutPrice { get; set; }

    public long Atmposition { get; set; }

    public double PredefinedIvforCall { get; set; }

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

    public DateTime ExpirationDate { get; set; }

    public virtual Active Active { get; set; } = null!;
}
