using AutoMapper;
using ClassLibrary1.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using my_erp.INFRASTRUCTURE;

namespace my_erp.APPLICATION.Purchasing.Queries.Handler;

public class GetAllPurchaseHandler(ErpOdooContext context,IMapper mapper):IRequestHandler<GetAllPurchaseQuery, List<PurchaseDto>>
{
    public async Task<List<PurchaseDto>> Handle(GetAllPurchaseQuery request, CancellationToken cancellationToken)
    {
        var purchase = await context.PurchaseOrders.Include(u=>u.PurchaseOrderLines).ThenInclude(u=>u.Product).ToListAsync();
        return mapper.Map<List<PurchaseDto>>(purchase);
    }
}