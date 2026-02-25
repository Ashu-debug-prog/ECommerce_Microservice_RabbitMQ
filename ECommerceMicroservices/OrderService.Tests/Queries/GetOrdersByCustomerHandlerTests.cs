using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using OrderService.Application.Queries;
using OrderService.Application.Handlers;
using OrderService.Infrastructure.Data;
using OrderService.Domain.Entities;

public class GetOrdersByCustomerHandlerTests
{
    private readonly AppDbContext _context;
    private readonly Mock<IDistributedCache> _cacheMock;

    public GetOrdersByCustomerHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _cacheMock = new Mock<IDistributedCache>();
    }

    [Fact]
    public async Task Handle_Should_Return_Orders()
    {
        // Arrange
        var customerId = Guid.NewGuid();

        _context.Orders.Add(new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            TotalAmount = 500
        });

        _context.SaveChanges();

        var handler = new GetOrdersByCustomerHandler(_context);

        var query = new GetOrdersByCustomerQuery(customerId);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);


    }
    [Fact]
    public async Task Handle_Should_Return_Empty_When_No_Orders()
    {
        var handler = new GetOrdersByCustomerHandler(_context);

        var query = new GetOrdersByCustomerQuery(Guid.NewGuid());

        var result = await handler.Handle(query, CancellationToken.None);

        result.Should().BeEmpty();
    }
}