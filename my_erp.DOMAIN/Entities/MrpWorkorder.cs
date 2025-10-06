using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class MrpWorkorder
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int ProductionId { get; set; }

    public int? ProductId { get; set; }

    public string? State { get; set; }

    public decimal? QtyProduced { get; set; }

    public decimal? QtyProducing { get; set; }

    public DateTime? DatePlannedStart { get; set; }

    public DateTime? DatePlannedFinished { get; set; }

    public DateTime? DateStart { get; set; }

    public DateTime? DateFinished { get; set; }

    public decimal? DurationExpected { get; set; }

    public decimal? Duration { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual MrpProduction Production { get; set; } = null!;
}
