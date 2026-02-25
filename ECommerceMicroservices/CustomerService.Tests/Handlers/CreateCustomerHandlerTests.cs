using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using CustomerService.Application.Commands;
using CustomerService.Application.Handlers;
using CustomerService.Infrastructure.Data;
using CustomerService.Domain.Entities;
using System;
using Microsoft.EntityFrameworkCore.InMemory;
using System.Threading;
using System.Threading.Tasks;

namespace CustomerService.Tests.Handlers;

public class CreateCustomerHandlerTests
{
    private readonly AppDbContext _context;
    private readonly CreateCustomerHandler _handler;

    public CreateCustomerHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique DB per test
            .Options;

        _context = new AppDbContext(options);
        _handler = new CreateCustomerHandler(_context);
    }

    [Fact]
    public async Task Handle_Should_Create_Customer_And_Return_Id()
    {
        // Arrange
        var command = new CreateCustomerCommand(
            "Ashish",
            "ashish@test.com"
        );

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();

        var customerInDb = await _context.Customers
            .FirstOrDefaultAsync(c => c.Email == "ashish@test.com");

        customerInDb.Should().NotBeNull();
        customerInDb!.Name.Should().Be("Ashish");
        customerInDb.Email.Should().Be("ashish@test.com");
    }
}