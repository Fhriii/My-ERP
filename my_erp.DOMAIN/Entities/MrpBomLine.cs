using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class MrpBomLine
{
    public int Id { get; set; }

    public int BomId { get; set; }

    public int ProductId { get; set; }

    public decimal? ProductQty { get; set; }

    public int? ProductUomId { get; set; }

    public int? OperationId { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual MrpBom Bom { get; set; } = null!;

    public virtual ProductProduct Product { get; set; } = null!;
}
