using CustomerManagement.Application.Dto;
using CustomerManagement.Application.Features.AddCustomer;
using CustomerManagement.Application.Features.Exceptions;
using CustomerManagement.Application.Features.ListCustomers;
using CustomerManagement.Application.Features.RemoveCustomer;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(IMediator mediator, ILogger<CustomersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>Add a customer</summary>
    [HttpPost]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Add([FromBody] CreateCustomerRequest request, CancellationToken ct)
    {
        _logger.LogInformation("API Add customer request received");
        try
        {
            var dto = await _mediator.Send(new AddCustomerCommand(request), ct);
            return Created($"/api/customers/{dto.Id}", dto);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            ValidationProblemDetails problemDetails = new()
            {
                Title = "Validation Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = "One or more validation errors occurred.",
                Instance = HttpContext.Request.Path,
                Errors = errors,
            };
            return ValidationProblem(problemDetails);
        }
        catch (CustomerAlreadyExistsException ex)
        {
            ValidationProblemDetails problemDetails = new()
            {
                Title = "Customer Already Exists",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path,
                Errors = new Dictionary<string, string[]> { { "Customer", new[] { ex.Message } } }
            };
            return ValidationProblem(problemDetails);
        }
    }

    /// <summary>Remove a customer by id</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove([FromRoute] Guid id, CancellationToken ct)
    {
        _logger.LogInformation("API Remove customer request received for {CustomerId}", id);
        var removed = await _mediator.Send(new RemoveCustomerCommand(id), ct);
        if (!removed) return NotFound();
        return NoContent();
    }

    /// <summary>List all customers</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CustomerDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        _logger.LogInformation("API List customers request received");
        var customers = await _mediator.Send(new ListCustomersQuery(), ct);
        return Ok(customers);
    }
}
