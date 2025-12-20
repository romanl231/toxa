using Domain.Abstraction;
using Domain.Entities;
using Domain.Repositories;

using MediatR;

namespace AL.Commands;

public sealed record AddOrderCommand(Guid ClientId, DateTime CreatedAt, Guid SeatId) : IRequest;

public sealed class AddOrderCommandHandler : IRequestHandler<AddOrderCommand>
{
    private readonly IClientRepository _clientRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public AddOrderCommandHandler(IClientRepository clientRepository, IUnitOfWork unitOfWork)
    {
        _clientRepository = clientRepository;
        _unitOfWork = unitOfWork;
    }
    
    public Task Handle(AddOrderCommand request, CancellationToken cancellationToken)
    {
        var client = _clientRepository.GetById(request.ClientId);
        var order = Order.CreateNew(request.SeatId, request.ClientId);
        if (client == null) return Task.CompletedTask;
        client.AddOrder(order);
        _unitOfWork.SaveChangesAsync();
        return Task.CompletedTask;
    }
}