namespace OrderService.Application.Events
{

    // This event represents that a new Order has been created
    // It will be published to RabbitMQ after order is saved in database
    public class OrderCreatedEvent
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
