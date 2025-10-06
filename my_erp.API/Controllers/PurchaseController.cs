using ClassLibrary1.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using my_erp.APPLICATION.Purchasing.Commands;
using my_erp.APPLICATION.Purchasing.Queries;
using my_erp.APPLICATION.Purchasing.Queries.Handler;

namespace my_erp.Controllers;

[ApiController]
[Route("[controller]")]
public class PurchaseController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> getAll()
    {
        var query = new GetAllPurchaseQuery();
        var sender = await mediator.Send(query);
        return Ok(sender);
    }

    [HttpPost]
    public async Task<IActionResult> addPurchaseOrder([FromBody] AddPurchaseDto dto)
    {
        var command = new AddPurchaseCommand(dto);
        var sender = await mediator.Send(command);
        return Ok(sender);
    } 
}