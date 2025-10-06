using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class ResCompany
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? CurrencyId { get; set; }

    public int? PartnerId { get; set; }

    public DateTime? CreateDate { get; set; }
}
