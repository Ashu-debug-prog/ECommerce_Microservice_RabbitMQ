using MediatR;//library 
using CustomerService.Application.DTOs;

namespace CustomerService.Application.Queries;

public record GetCustomerByIdQuery(Guid Id)
    : IRequest<CustomerDto?>;//interface from mediatR