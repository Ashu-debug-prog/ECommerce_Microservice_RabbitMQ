using MediatR;
using Microsoft.AspNetCore.Mvc;
using CustomerService.Application.Commands;
using CustomerService.Application.DTOs;
using CustomerService.Application.Queries;

namespace CustomerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    // IMediator is the core interface from MediatR
    private readonly IMediator _mediator;

    // Constructor Injection (Dependency Injection)
    // ASP.NET Core automatically injects IMediator
    public CustomerController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCustomerCommand command)
    {
        // Instead of calling service directly,
        // we send command to MediatR

        // MediatR finds corresponding CommandHandler
        // Example: CreateCustomerCommandHandler
        var customerId = await _mediator.Send(command);
        return Ok(customerId);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetCustomerByIdQuery(id));

        if (result == null)
            return NotFound();//if not found gives 404

        return Ok(result);// if founds gives 200 ok
    }
}