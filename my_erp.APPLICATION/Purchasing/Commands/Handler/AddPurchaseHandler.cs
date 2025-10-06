using AutoMapper;
using ClassLibrary1.DTOs;
using MediatR;
using my_erp.DOMAIN.my_erp.DOMAIN.Entities;
using my_erp.INFRASTRUCTURE;

namespace my_erp.APPLICATION.Purchasing.Commands.Handler;

public class AddPurchaseHandler(ErpOdooContext context, IMapper mapper):IRequestHandler<AddPurchaseCommand,AddPurchaseDto>
{
    public async Task<AddPurchaseDto> Handle(AddPurchaseCommand request, CancellationToken cancellationToken)
    {
        var poName = request.PurchaseData.Name;
        if(poName == null)
        {
            throw new  Exception("POName is null");
        }
        else if(context.PurchaseOrders.FirstOrDefault(o=>o.Name == poName) != null)
        {
            throw new  Exception("POName is already exist");
        }
        else
        {
            var amountTotal = request.PurchaseData.PurchaseOrderLines.Sum(line => line.PriceSubtotal);
            var newPo = new PurchaseOrder
            {
                Name = poName,
                PartnerId = request.PurchaseData.PartnerId,
                CreateDate = DateTime.Now,
                DateOrder = request.PurchaseData.DateOrder,
                DatePlanned = request.PurchaseData.DatePlanned,
                InvoiceStatus = "no",
                State = "draft",
                CompanyId = 1,
                CreateUid = 2,
                WriteDate = DateTime.Now,
                AmountTotal = amountTotal
            };
            foreach (var lineDto in request.PurchaseData.PurchaseOrderLines)
            {
                var newPoLine = new PurchaseOrderLine
                {
                    ProductId = lineDto.ProductId,
                    ProductQty = lineDto.ProductQty,
                    ProductUom = lineDto.ProductUom,
                    PriceUnit = lineDto.PriceUnit,
                    PriceSubtotal = lineDto.PriceSubtotal, 
                    DatePlanned = lineDto.DatePlanned,
                    State = "draft", 
                };
            
                newPo.PurchaseOrderLines.Add(newPoLine);
            }
            await context.PurchaseOrders.AddAsync(newPo, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            var resultDto = mapper.Map<AddPurchaseDto>(newPo);
        
            return resultDto;

        }
    }
}