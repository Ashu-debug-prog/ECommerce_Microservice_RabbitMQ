using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using OrderService.Application.Commands;
using OrderService.Application.Exceptions;
using OrderService.Application.Handlers;
using OrderService.Application.Interfaces;
using OrderService.Infrastructure.Data;
using Polly.CircuitBreaker;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Moq.Protected;

public class CreateOrderCircuitBreakerTests
{
    [Fact]
    public async Task Handle_Should_Throw_ServiceUnavailable_When_HttpRequestException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        // Mock HttpClient to throw HttpRequestException
        var httpMessageHandlerMock = new Mock<HttpMessageHandler>();

        httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException());

        var httpClient = new HttpClient(httpMessageHandlerMock.Object)
        {
            BaseAddress = new Uri("https://localhost:7120/") // ✅ Fix relative URL issue
        };

        var factoryMock = new Mock<IHttpClientFactory>();
        factoryMock
            .Setup(x => x.CreateClient("CustomerService"))
            .Returns(httpClient);

        var cacheMock = new Mock<IDistributedCache>();

        // ✅ Fix extension method issue (mock GetAsync, not GetStringAsync)
        cacheMock
            .Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null); // Force cache miss

        var loggerMock = new Mock<ILogger<CreateOrderHandler>>();
        var publisherMock = new Mock<IMessagePublisher>();

        var handler = new CreateOrderHandler(
            context,
            factoryMock.Object,
            cacheMock.Object,
            loggerMock.Object,
            publisherMock.Object);

        var command = new CreateOrderCommand(Guid.NewGuid(), 500);

        // Act
        Func<Task> act = async () =>
            await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ServiceUnavailableException>();
    }

    [Fact]
    public async Task Handle_Should_Throw_ServiceUnavailable_When_Circuit_Is_Open()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        var httpMessageHandlerMock = new Mock<HttpMessageHandler>();

        httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new BrokenCircuitException());

        var httpClient = new HttpClient(httpMessageHandlerMock.Object)
        {
            BaseAddress = new Uri("https://localhost:7120/") // ✅ Fix relative URL issue
        };

        var factoryMock = new Mock<IHttpClientFactory>();
        factoryMock
            .Setup(x => x.CreateClient("CustomerService"))
            .Returns(httpClient);

        var cacheMock = new Mock<IDistributedCache>();

        // ✅ Fix extension method issue
        cacheMock
            .Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);

        var loggerMock = new Mock<ILogger<CreateOrderHandler>>();
        var publisherMock = new Mock<IMessagePublisher>();

        var handler = new CreateOrderHandler(
            context,
            factoryMock.Object,
            cacheMock.Object,
            loggerMock.Object,
            publisherMock.Object);

        var command = new CreateOrderCommand(Guid.NewGuid(), 500);

        Func<Task> act = async () =>
            await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ServiceUnavailableException>();
    }
}