using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class ProductProduct
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? DefaultCode { get; set; }

    public string? Barcode { get; set; }

    public string? Type { get; set; }

    public int? CategId { get; set; }

    public int? UomId { get; set; }

    public int? UomPoId { get; set; }

    public string? Tracking { get; set; }

    public bool? Active { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual ICollection<MrpBomLine> MrpBomLines { get; set; } = new List<MrpBomLine>();

    public virtual ICollection<MrpBom> MrpBoms { get; set; } = new List<MrpBom>();

    public virtual ICollection<MrpProduction> MrpProductions { get; set; } = new List<MrpProduction>();

    public virtual ICollection<PurchaseOrderLine> PurchaseOrderLines { get; set; } = new List<PurchaseOrderLine>();

    public virtual ICollection<SaleOrderLine> SaleOrderLines { get; set; } = new List<SaleOrderLine>();

    public virtual ICollection<StockMove> StockMoves { get; set; } = new List<StockMove>();

    public virtual ICollection<StockQuant> StockQuants { get; set; } = new List<StockQuant>();
}
