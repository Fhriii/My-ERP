using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using my_erp.INFRASTRUCTURE;

namespace ClassLibrary1.User.Commands.Handler;


public class LoginHandler(IConfiguration configuration, ErpOdooContext context):IRequestHandler<LoginCommand,object>
{
    public async Task<object> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = context.ResUsers.FirstOrDefault(u => u.Login == request.UserName);
        if (user == null)
        {
            return new{ error = "Username salah" };
        }

    
    

        if (user.Password != request.Password)
        {
            return new{ error = "Password salah" };
        }
    
        var key =new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]{
            new Claim(ClaimTypes.Name,user.Login),
            new Claim(ClaimTypes.NameIdentifier,user.Id.ToString())

        };

        var token = new JwtSecurityToken(

            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims : claims,
            expires:DateTime.UtcNow.AddHours(1),
            signingCredentials:creds
        );
        return new { token =new JwtSecurityTokenHandler().WriteToken(token)} ;
    }
}

