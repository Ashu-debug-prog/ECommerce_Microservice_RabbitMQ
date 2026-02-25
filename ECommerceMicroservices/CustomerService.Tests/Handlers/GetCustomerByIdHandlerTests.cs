using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using CustomerService.Application.Queries;
using CustomerService.Application.Handlers;
using CustomerService.Infrastructure.Data;
using CustomerService.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace CustomerService.Tests.Handlers;

public class GetCustomerByIdHandlerTests
{
    private readonly AppDbContext _context;
    private readonly GetCustomerByIdHandler _handler;

    public GetCustomerByIdHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _handler = new GetCustomerByIdHandler(_context);
    }

    [Fact]
    public async Task Handle_Should_Return_CustomerDto_When_Customer_Exists()
    {
        // Arrange
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = "Ashish",
            Email = "ashish@test.com",
            CreatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        var query = new GetCustomerByIdQuery(customer.Id);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(customer.Id);
        result.Name.Should().Be("Ashish");
        result.Email.Should().Be("ashish@test.com");
    }

    [Fact]
    public async Task Handle_Should_Return_Null_When_Customer_Not_Found()
    {
        // Arrange
        var query = new GetCustomerByIdQuery(Guid.NewGuid());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}