using AutoMapper;
using ClassLibrary1.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using my_erp.INFRASTRUCTURE;

namespace ClassLibrary1.Products.Queries.Handler;

public class GetAllProductHandler(ErpOdooContext context,IMapper mapper):IRequestHandler<GetAllProductQuery, List<ProductsDto>>
{
    public async Task<List<ProductsDto>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
    {
        var product = await context.ProductProducts.ToListAsync();
        return mapper.Map<List<ProductsDto>>(product);
    }
}