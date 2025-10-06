using MediatR;
using Microsoft.AspNetCore.Mvc;
using my_erp.APPLICATION.Inventories.Queries;

namespace my_erp.Controllers;

[ApiController]
[Route("[controller]")]
public class InventoryController(IMediator mediator) : ControllerBase
{
   [HttpGet]
    public async Task<IActionResult> getAll()
    {
        var inventory = new GetAllInventories();
        var result = await mediator.Send(inventory);
        return Ok(result);
    }
}