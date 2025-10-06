using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class StockMove
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int ProductId { get; set; }

    public decimal? ProductUomQty { get; set; }

    public int? ProductUom { get; set; }

    public int? LocationId { get; set; }

    public int? LocationDestId { get; set; }

    public string? State { get; set; }

    public string? MoveType { get; set; }

    public string? Origin { get; set; }

    public string? Reference { get; set; }

    public decimal? QuantityDone { get; set; }

    public DateTime? Date { get; set; }

    public DateTime? DateExpected { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual ProductProduct Product { get; set; } = null!;
}
