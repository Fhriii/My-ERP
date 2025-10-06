using ClassLibrary1.DTOs;
using MediatR;

namespace my_erp.APPLICATION.Purchasing.Queries;

public class GetAllPurchaseQuery:IRequest<List<PurchaseDto>>
{
    
}