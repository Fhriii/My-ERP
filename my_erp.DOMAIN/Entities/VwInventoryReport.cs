using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class VwInventoryReport
{
    public string ProductName { get; set; } = null!;

    public string? DefaultCode { get; set; }

    public string LocationName { get; set; } = null!;

    public decimal? Quantity { get; set; }

    public decimal? ReservedQuantity { get; set; }

    public decimal? AvailableQuantity { get; set; }
}
