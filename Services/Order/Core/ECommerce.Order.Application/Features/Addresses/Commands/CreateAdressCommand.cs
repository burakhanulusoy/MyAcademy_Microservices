using MediatR;

namespace ECommerce.Order.Application.Features.Addresses.Commands
{
    public record CreateAdressCommand(    string UserId,
                                          string FirstName,
                                          string LastName,
                                          string City,
                                          string District,
                                          string AdressLine):IRequest
    {

    }
   
}
