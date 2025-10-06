using System;
using System.Collections.Generic;

namespace my_erp.DOMAIN.my_erp.DOMAIN.Entities;

public partial class StockQuant
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int LocationId { get; set; }

    public decimal? Quantity { get; set; }

    public decimal? ReservedQuantity { get; set; }

    public int? LotId { get; set; }

    public int? PackageId { get; set; }

    public DateTime? InDate { get; set; }

    public int? CompanyId { get; set; }

    public virtual StockLocation Location { get; set; } = null!;

    public virtual ProductProduct Product { get; set; } = null!;
    
    // Domain Methods
    public void IncreaseQuantity(decimal quantity)
    {
        if (quantity <= 0) throw new Exception("Quantity must be positive");
        Quantity += quantity;
    }
    
    public void DecreaseQuantity(decimal quantity)
    {
        if (quantity <= 0) throw new Exception("Quantity must be positive");
        if (Quantity < quantity) 
            throw new Exception("Insufficient stock");
        Quantity -= quantity;
    }
    
    public void ReserveQuantity(decimal quantity)
    {
        if (quantity <= 0) throw new Exception("Quantity must be positive");
        if (Quantity < quantity)
            throw new Exception("Insufficient available stock");
        ReservedQuantity += quantity;
    }
    
    public void UnreserveQuantity(decimal quantity)
    {
        if (quantity <= 0) throw new Exception("Quantity must be positive");
        if (ReservedQuantity < quantity)
            throw new Exception("Insufficient reserved quantity");
        ReservedQuantity -= quantity;
    }
}
