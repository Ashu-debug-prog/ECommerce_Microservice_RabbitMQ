using MediatR;

namespace CustomerService.Application.Commands;

public record CreateCustomerCommand(string Name, string Email)
    : IRequest<Guid>;