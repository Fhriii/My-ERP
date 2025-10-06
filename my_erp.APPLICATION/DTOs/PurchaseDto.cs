using my_erp.DOMAIN.my_erp.DOMAIN.Entities;

namespace ClassLibrary1.DTOs;

public class PurchaseDto
{
    
    public string Name { get; set; } = null!;
    
    public DateTime? DateOrder { get; set; }

    public DateTime? DatePlanned { get; set; }

    public string? State { get; set; }

    public string? InvoiceStatus { get; set; }

    public decimal? AmountTotal { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? WriteDate { get; set; }
    
    public virtual ICollection<PurchaseDetailDto> PurchaseOrderLines { get; set; } = new List<PurchaseDetailDto>();    
}

public class PurchaseDetailDto
{
    public int Id { get; set; }
    
        public int OrderId { get; set; }
    
        public int ProductId { get; set; }
    
        public decimal? ProductQty { get; set; }
    
        public int? ProductUom { get; set; }
    
        public decimal? PriceUnit { get; set; }
    
        public decimal? PriceSubtotal { get; set; }
    
        public DateTime? DatePlanned { get; set; }
    
        public decimal? QtyReceived { get; set; }
    
        public decimal? QtyInvoiced { get; set; }
    
        public string? State { get; set; }
    
        public DateTime? CreateDate { get; set; }
        
        public virtual ProductsDto Product { get; set; } = null!;
}

public class AddPurchaseDto
{
    public string Name { get; set; } = null!;
 
    public int PartnerId { get; set; }

    public DateTime? DateOrder { get; set; }

    public DateTime? DatePlanned { get; set; }
    
    public virtual ICollection<AddPurchaseDetailDto> PurchaseOrderLines { get; set; } = new List<AddPurchaseDetailDto>();    
}

public class AddPurchaseDetailDto
{
    
    public decimal? ProductQty { get; set; }
    public int ProductId { get; set; }
    public int? ProductUom { get; set; }
    
    public decimal? PriceUnit { get; set; }
    
    public decimal? PriceSubtotal { get; set; }
    
    public DateTime? DatePlanned { get; set; }
    
    // public virtual ProductsDto Product { get; set; } = null!;
}

