namespace OrderService.Application.Interfaces;

public interface IMessagePublisher
{
    void Publish<T>(T message);
}