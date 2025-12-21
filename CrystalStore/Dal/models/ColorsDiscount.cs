using System;
using System.Collections.Generic;

namespace Dal.models;

public partial class ColorsDiscount
{
    public string? Color { get; set; }

    public decimal? DiscountPercent { get; set; }
}
