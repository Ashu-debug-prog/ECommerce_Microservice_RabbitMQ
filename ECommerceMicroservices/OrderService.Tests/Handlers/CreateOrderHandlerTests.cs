using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using OrderService.Application.Commands;
using OrderService.Application.Events;
using OrderService.Application.Handlers;
using OrderService.Application.Interfaces;
using OrderService.Infrastructure.Data;

public class CreateOrderHandlerTests
{
    private readonly CreateOrderHandler _handler;
    private readonly Mock<IHttpClientFactory> _httpFactoryMock;
    private readonly Mock<IDistributedCache> _cacheMock;
    private readonly Mock<ILogger<CreateOrderHandler>> _loggerMock;
    private readonly Mock<IMessagePublisher> _publisherMock;

    public CreateOrderHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        _httpFactoryMock = new Mock<IHttpClientFactory>();
        _cacheMock = new Mock<IDistributedCache>();
        _loggerMock = new Mock<ILogger<CreateOrderHandler>>();
        _publisherMock = new Mock<IMessagePublisher>();

        _handler = new CreateOrderHandler(
            context,
            _httpFactoryMock.Object,
            _cacheMock.Object,
            _loggerMock.Object,
            _publisherMock.Object
        );
    }

    [Fact]
    public async Task Handle_Should_Create_Order_And_Publish_Event()
    {
        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            500
        );

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();

        _publisherMock.Verify(
            x => x.Publish(It.IsAny<OrderCreatedEvent>()),
            Times.Once);
    }
}