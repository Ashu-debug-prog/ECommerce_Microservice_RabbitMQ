namespace OrderService.Application.Exceptions;

public class ServiceUnavailableException : Exception//Custtom Exception inhertiting from exception class
{
    public ServiceUnavailableException(string message) : base(message)
    {
    }
}