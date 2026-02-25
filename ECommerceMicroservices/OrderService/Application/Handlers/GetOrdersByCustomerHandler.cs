using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderService.Infrastructure.Data;
using OrderService.Application.DTOs;
using OrderService.Application.Queries;

namespace OrderService.Application.Handlers;

public class GetOrdersByCustomerHandler
    : IRequestHandler<GetOrdersByCustomerQuery, List<OrderDto>>
{
    private readonly AppDbContext _context;

    public GetOrdersByCustomerHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderDto>> Handle(
        GetOrdersByCustomerQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await _context.Orders
            .AsNoTracking()// its Read operation so need of tracking
            .Where(o => o.CustomerId == request.CustomerId)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                CustomerId = o.CustomerId,
                TotalAmount = o.TotalAmount,
                OrderDate = o.OrderDate
            })
            .ToListAsync(cancellationToken);

        return orders;
    }
}