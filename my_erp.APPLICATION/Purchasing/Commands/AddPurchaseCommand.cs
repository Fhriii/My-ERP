using ClassLibrary1.DTOs;
using MediatR;

namespace my_erp.APPLICATION.Purchasing.Commands;

public class AddPurchaseCommand:IRequest<AddPurchaseDto>
{
    public AddPurchaseDto PurchaseData { get; }

    public AddPurchaseCommand(AddPurchaseDto purchaseData)
    {
        PurchaseData = purchaseData;
    }
}