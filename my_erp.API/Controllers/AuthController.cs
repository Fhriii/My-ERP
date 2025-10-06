using ClassLibrary1.User.Commands;
using ClassLibrary1.User.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace my_erp.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Login([FromBody]LoginDto dto)
    {
        var command  = new LoginCommand{UserName = dto.name,Password = dto.password};
        var login =await mediator.Send(command);  
        return Ok(login);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllUserQuery();
        var user = await mediator.Send(query);

        return Ok(user);
    }
}

public record LoginDto(string name ,string password);
