using AutoMapper;
using ClassLibrary1.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using my_erp.INFRASTRUCTURE;

namespace my_erp.APPLICATION.Inventories.Queries.Handler;

public class GetAllInventoriesHandler(ErpOdooContext context,IMapper mapper):IRequestHandler<GetAllInventories, List<InventoriesDto>>
{
    public async Task<List<InventoriesDto>> Handle(GetAllInventories request, CancellationToken cancellationToken)
    {
        var inventories = await context.StockQuants.Include(u=>u.Product).ToListAsync();
        return mapper.Map<List<InventoriesDto>>(inventories) ;
    }
}