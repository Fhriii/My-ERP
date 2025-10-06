using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class SaleOrder
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int PartnerId { get; set; }

    public DateTime? DateOrder { get; set; }

    public DateTime? ValidityDate { get; set; }

    public string? State { get; set; }

    public decimal? AmountTotal { get; set; }

    public decimal? AmountTax { get; set; }

    public decimal? AmountUntaxed { get; set; }

    public int? CompanyId { get; set; }

    public int? CreateUid { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? WriteDate { get; set; }

    public virtual ResPartner Partner { get; set; } = null!;

    public virtual ICollection<SaleOrderLine> SaleOrderLines { get; set; } = new List<SaleOrderLine>();
}
