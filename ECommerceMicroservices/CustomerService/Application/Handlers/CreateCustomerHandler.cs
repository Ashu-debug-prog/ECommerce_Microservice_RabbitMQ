using MediatR;
using CustomerService.Infrastructure.Data;
using CustomerService.Domain.Entities;
using CustomerService.Application.Commands;

namespace CustomerService.Application.Handlers;

// This class handles CreateCustomerCommand & It returns a Guid (newly created Customer Id)
public class CreateCustomerHandler
    : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly AppDbContext _context;

    public CreateCustomerHandler(AppDbContext context)
    {
        _context = context;
    }

    // This method runs when _mediator.Send(CreateCustomerCommand) is called
    public async Task<Guid> Handle(
        CreateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        //create new customer Entity
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}