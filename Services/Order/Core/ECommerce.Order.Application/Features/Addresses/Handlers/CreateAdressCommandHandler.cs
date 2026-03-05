using ECommerce.Order.Application.Features.Addresses.Commands;
using ECommerce.Order.Application.Interfaces;
using ECommerce.Order.Domain.Entities;
using Mapster;
using MediatR;

namespace ECommerce.Order.Application.Features.Addresses.Handlers
{
    internal class CreateAdressCommandHandler(IRepository<Adress> _repository) : IRequestHandler<CreateAdressCommand>
    {
        public async Task Handle(CreateAdressCommand request, CancellationToken cancellationToken)
        {
           
            var adress=request.Adapt<Adress>();

            await _repository.CreateAsync(adress);

        }
    }
}
