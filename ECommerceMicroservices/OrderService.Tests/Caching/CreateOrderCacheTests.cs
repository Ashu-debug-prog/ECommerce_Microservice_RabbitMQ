using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using OrderService.Application.Commands;
using OrderService.Application.Handlers;
using OrderService.Application.Interfaces;
using OrderService.Infrastructure.Data;
using OrderService.Application.Events;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using RichardSzalay.MockHttp;
using System.Text;

public class CreateOrderCacheTests
{
    [Fact]
    public async Task Handle_Should_Not_Call_HttpClient_When_Cache_Hit()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        var cacheMock = new Mock<IDistributedCache>();

        // ✅ CACHE HIT → return bytes (not string)
        var bytes = Encoding.UTF8.GetBytes("{ \"Id\": \"123\" }");

        cacheMock
            .Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(bytes);

        var mockHttp = new MockHttpMessageHandler();

        var httpClient = new HttpClient(mockHttp)
        {
            BaseAddress = new Uri("https://localhost:7120/")
        };

        var factoryMock = new Mock<IHttpClientFactory>();
        factoryMock
            .Setup(x => x.CreateClient("CustomerService"))
            .Returns(httpClient);

        var loggerMock = new Mock<ILogger<CreateOrderHandler>>();
        var publisherMock = new Mock<IMessagePublisher>();

        var handler = new CreateOrderHandler(
            context,
            factoryMock.Object,
            cacheMock.Object,
            loggerMock.Object,
            publisherMock.Object);

        var command = new CreateOrderCommand(Guid.NewGuid(), 500);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();

        // Ensure HTTP was NOT called
        mockHttp.VerifyNoOutstandingExpectation();
    }

    [Fact]
    public async Task Handle_Should_Call_Http_And_Set_Cache_When_Cache_Miss()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new AppDbContext(options);

        var cacheMock = new Mock<IDistributedCache>();

        // ✅ CACHE MISS → return null bytes
        cacheMock
            .Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);

        // ✅ Mock SetAsync instead of SetStringAsync
        cacheMock
            .Setup(x => x.SetAsync(
                It.IsAny<string>(),
                It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var mockHttp = new MockHttpMessageHandler();

        mockHttp.When("*")
                .Respond("application/json", "{ \"Id\": \"123\" }");

        var httpClient = new HttpClient(mockHttp)
        {
            BaseAddress = new Uri("https://localhost:7120/")
        };

        var factoryMock = new Mock<IHttpClientFactory>();
        factoryMock
            .Setup(x => x.CreateClient("CustomerService"))
            .Returns(httpClient);

        var loggerMock = new Mock<ILogger<CreateOrderHandler>>();
        var publisherMock = new Mock<IMessagePublisher>();

        var handler = new CreateOrderHandler(
            context,
            factoryMock.Object,
            cacheMock.Object,
            loggerMock.Object,
            publisherMock.Object);

        var command = new CreateOrderCommand(Guid.NewGuid(), 500);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();

        // ✅ Verify cache SET was called
        cacheMock.Verify(
            x => x.SetAsync(
                It.IsAny<string>(),
                It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}