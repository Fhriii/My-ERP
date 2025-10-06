using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class VwSalesPerformance
{
    public string OrderNumber { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public DateTime? DateOrder { get; set; }

    public decimal? AmountTotal { get; set; }

    public string? State { get; set; }

    public int? LineCount { get; set; }
}
