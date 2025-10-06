using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class PurchaseOrderLine
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public decimal? ProductQty { get; set; }

    public int? ProductUom { get; set; }

    public decimal? PriceUnit { get; set; }

    public decimal? PriceSubtotal { get; set; }

    public DateTime? DatePlanned { get; set; }

    public decimal? QtyReceived { get; set; }

    public decimal? QtyInvoiced { get; set; }

    public string? State { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual PurchaseOrder Order { get; set; } = null!;

    public virtual ProductProduct Product { get; set; } = null!;
}
