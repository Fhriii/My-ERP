namespace ClassLibrary1.DTOs;

public class InventoriesDto
{
    public int LocationId { get; set; }

    public decimal? Quantity { get; set; }

    public decimal? ReservedQuantity { get; set; }
    
    public DateTime? InDate { get; set; }
    public ProductsDto Products{ get; set; }


}