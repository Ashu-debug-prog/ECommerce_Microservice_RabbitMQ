using MediatR;
using Microsoft.EntityFrameworkCore;
using CustomerService.Infrastructure.Data;
using CustomerService.Application.DTOs;
using CustomerService.Application.Queries;

namespace CustomerService.Application.Handlers;

public class GetCustomerByIdHandler
    : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly AppDbContext _context;

    public GetCustomerByIdHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerDto?> Handle(
        GetCustomerByIdQuery request,
        CancellationToken cancellationToken)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (customer == null)
            return null;

        return new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email
        };
    }
}