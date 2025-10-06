using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class ProductCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? ParentId { get; set; }

    public DateTime? CreateDate { get; set; }
}
