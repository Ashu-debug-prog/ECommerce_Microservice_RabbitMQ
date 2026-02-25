using MediatR;
using OrderService.Infrastructure.Data;
using Microsoft.Extensions.Caching.Distributed;
using OrderService.Domain.Entities;
using OrderService.Application.Commands;
using OrderService.Application.Exceptions;
using Polly.CircuitBreaker;
using Microsoft.Extensions.Logging;
using OrderService.Application.Events;
using OrderService.Infrastructure.Messaging;
using OrderService.Application.Interfaces;

namespace OrderService.Application.Handlers;

public class CreateOrderHandler// Handles CreateOrderCommand and returns OrderId
    : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly AppDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly IDistributedCache _cache;
    private readonly ILogger<CreateOrderHandler> _logger;
    private readonly IMessagePublisher _publisher;

    // Constructor injection
    public CreateOrderHandler(
        AppDbContext context,
        IHttpClientFactory factory,
        IDistributedCache cache,
        ILogger<CreateOrderHandler> logger,
        IMessagePublisher publisher)
    {
        _context = context;
        _httpClient = factory.CreateClient("CustomerService");
        _cache = cache;
        _logger = logger;
        _publisher = publisher;
    }

    public async Task<Guid> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        // Create cache key
        var cacheKey = $"customer:{request.CustomerId}";

        _logger.LogInformation("Checking cache for key: {CacheKey}", cacheKey);
        // Try to get customer from cache
        string? customerJson = await _cache.GetStringAsync(cacheKey, cancellationToken);
        //cache not found(cache miss)
        if (customerJson == null)
        {
            _logger.LogInformation("CACHE MISS for CustomerId: {CustomerId}", request.CustomerId);

            try
            {
                _logger.LogInformation("Calling CustomerService for CustomerId: {CustomerId}", request.CustomerId);
                // Call CustomerService API
                var response = await _httpClient.GetAsync(
                    $"api/customer/{request.CustomerId}",
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Customer not found: {CustomerId}", request.CustomerId);
                    throw new Exception("Customer does not exist");
                }

                customerJson = await response.Content.ReadAsStringAsync(cancellationToken);
                // Store result in cache for 5 minutes
                await _cache.SetStringAsync(
                    cacheKey,
                    customerJson,
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                    },
                    cancellationToken);

                _logger.LogInformation("Customer cached successfully for CustomerId: {CustomerId}", request.CustomerId);
            }
            // Circuit breaker open from polly library
            catch (BrokenCircuitException)
            {
                _logger.LogError("Circuit breaker OPEN for CustomerService");
                throw new ServiceUnavailableException(
                    "Customer service is currently unavailable. Please try again later.");
            }
            catch (HttpRequestException ex)//this happens when service is down/network failure
            {
                _logger.LogError(ex, "CustomerService is DOWN");
                throw new ServiceUnavailableException(
                    "Customer service is currently down.");
            }
        }
        else
        {
            _logger.LogInformation("CACHE HIT for CustomerId: {CustomerId}", request.CustomerId);
        }
        //creating new order and saving it to database
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            TotalAmount = request.TotalAmount,
            OrderDate = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        var orderCreatedEvent = new OrderCreatedEvent
        {
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            TotalAmount = order.TotalAmount
        };

        _publisher.Publish(orderCreatedEvent);//This sends the event to RabbitMQ

        _logger.LogInformation("OrderCreated event published for OrderId: {OrderId}", order.Id);

        _logger.LogInformation("Order created successfully with OrderId: {OrderId}", order.Id);

        return order.Id;
    }
}