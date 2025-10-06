using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class MrpProduction
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ProductId { get; set; }

    public decimal? ProductQty { get; set; }

    public int? ProductUomId { get; set; }

    public int? BomId { get; set; }

    public string? State { get; set; }

    public DateTime? DatePlannedStart { get; set; }

    public DateTime? DatePlannedFinished { get; set; }

    public DateTime? DateStart { get; set; }

    public DateTime? DateFinished { get; set; }

    public int? CompanyId { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual MrpBom? Bom { get; set; }

    public virtual ICollection<MrpWorkorder> MrpWorkorders { get; set; } = new List<MrpWorkorder>();

    public virtual ProductProduct Product { get; set; } = null!;
}
