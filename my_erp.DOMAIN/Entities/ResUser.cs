using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class ResUser
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool? Active { get; set; }

    public int? PartnerId { get; set; }

    public int? CompanyId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? WriteDate { get; set; }
    public virtual ResPartner? Partner { get; set; }

}
