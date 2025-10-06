using my_erp.DOMAIN.my_erp.DOMAIN.Entities;

namespace ClassLibrary1.DTOs;

public class UserDto
{
    public string Login { get; set; }
    public PartnerDto Partner { get; set; }
}


public class PartnerDto
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
}

