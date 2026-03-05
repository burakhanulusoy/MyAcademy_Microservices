using ECommerce.Order.Application.Features.Addresses.Commands;
using ECommerce.Order.Application.Interfaces;
using ECommerce.Order.Domain.Entities;
using Mapster;
using MediatR;

namespace ECommerce.Order.Application.Features.Addresses.Handlers
{
    public class UpdateAdressCommandHandler(IRepository<Adress> _repository) : IRequestHandler<UpdateAdressCommand>
    {
        public async Task Handle(UpdateAdressCommand request, CancellationToken cancellationToken)
        {

            var adress = await _repository.GetByIdAsync(request.Id);
            if (adress is null)
            {


                throw new Exception("adress not found");

            }

            request.Adapt(adress);
            await _repository.UpdateAsync(adress);


        }
    }
}
