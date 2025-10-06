using ClassLibrary1.DTOs;
using MediatR;

namespace ClassLibrary1.Products.Commands;

public class CreateProductCommand:IRequest<ProductsDto>
{
    public string Name { get; set; } = null!;

    public string? DefaultCode { get; set; }

    public string? Barcode { get; set; }

    public string? Type { get; set; }

    public int? CategId { get; set; }

    public int? UomId { get; set; }

    public int? UomPoId { get; set; }

    public string? Tracking { get; set; }

    public bool? Active { get; set; }

    public DateTime? CreateDate { get; set; }
}