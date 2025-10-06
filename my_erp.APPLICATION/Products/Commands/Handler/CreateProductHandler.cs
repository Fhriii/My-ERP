using AutoMapper;
using ClassLibrary1.DTOs;
using MediatR;
using my_erp.DOMAIN.my_erp.DOMAIN.Entities;
using my_erp.INFRASTRUCTURE;

namespace ClassLibrary1.Products.Commands.Handler;

public class CreateProductHandler(IMapper mapper,ErpOdooContext context):IRequestHandler<CreateProductCommand,ProductsDto>
{
    public async Task<ProductsDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var productNew = new ProductProduct
        {
            Name = request.Name,
            Barcode = request.Barcode,
            Type = request.Type,
            CategId = request.CategId,
            Active = request.Active,
            DefaultCode = request.DefaultCode,
            CreateDate = DateTime.Now,
            Tracking = request.Tracking,
            UomId = request.UomId,
            UomPoId = request.UomPoId

        };
        context.ProductProducts.Add(productNew);
        await context.SaveChangesAsync();
        return mapper.Map<ProductsDto>(productNew);
    }
}