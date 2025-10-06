using ClassLibrary1.DTOs;
using MediatR;

namespace ClassLibrary1.User.Queries;

public class GetAllUserQuery:IRequest<List<UserDto>>
{
    
}