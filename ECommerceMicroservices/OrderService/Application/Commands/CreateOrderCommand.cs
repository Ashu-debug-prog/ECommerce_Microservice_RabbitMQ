using MediatR;

namespace OrderService.Application.Commands;

public record CreateOrderCommand(Guid CustomerId, decimal TotalAmount)
    : IRequest<Guid>;