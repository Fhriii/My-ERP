using MediatR;
namespace ClassLibrary1.User.Commands;

public class LoginCommand:IRequest<object>
{
    public string UserName { get; set; }
    public string Password { get; set; }
}
