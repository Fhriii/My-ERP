using ClassLibrary1.Products.Commands;
using ClassLibrary1.Products.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace my_erp.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var query = new GetAllProductQuery();
        var product = await mediator.Send(query);
        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand cmd)
    {
        var command = new CreateProductCommand{ 
            Name = cmd.Name,
            Barcode = cmd.Barcode,
            Active = cmd.Active,
            CategId = cmd.CategId,
            CreateDate = cmd.CreateDate,
            DefaultCode = cmd.DefaultCode,
            Tracking = cmd.Tracking,
            Type = cmd.Type,
            UomId = cmd.UomId,
            UomPoId = cmd.UomPoId
        };

        var result = await mediator.Send(command);

        return Ok(result);
        
    }
}