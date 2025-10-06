using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class StockLocation
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? LocationId { get; set; }

    public string? Usage { get; set; }

    public bool? ScrapLocation { get; set; }

    public bool? ReturnLocation { get; set; }

    public bool? Active { get; set; }

    public virtual ICollection<StockQuant> StockQuants { get; set; } = new List<StockQuant>();
}
