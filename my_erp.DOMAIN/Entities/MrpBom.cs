using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class MrpBom
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public int ProductId { get; set; }

    public decimal? ProductQty { get; set; }

    public int? ProductUomId { get; set; }

    public string? Type { get; set; }

    public bool? Active { get; set; }

    public int? CompanyId { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual ICollection<MrpBomLine> MrpBomLines { get; set; } = new List<MrpBomLine>();

    public virtual ICollection<MrpProduction> MrpProductions { get; set; } = new List<MrpProduction>();

    public virtual ProductProduct Product { get; set; } = null!;
}
