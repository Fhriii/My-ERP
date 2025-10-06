using System.Security.Claims;
using AutoMapper;
using ClassLibrary1.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using my_erp.INFRASTRUCTURE;

namespace ClassLibrary1.User.Queries.Handler;

public class GetAllUserHandler(ErpOdooContext context,IMapper mapper):IRequestHandler<GetAllUserQuery, List<UserDto>>
{
    public async Task<List<UserDto>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
    {
        var user = await context.ResUsers
            .Include(u => u.Partner) 
            .ToListAsync(); 
        return mapper.Map<List<UserDto>>(user);
    }
}