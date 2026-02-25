namespace CustomerService.Application.Events;

//this is a event that tells order has been created publised by orderservice and consume by customerservice
public class OrderCreatedEvent
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
}