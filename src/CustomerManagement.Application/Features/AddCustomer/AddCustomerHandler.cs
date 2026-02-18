using AutoMapper;
using CustomerManagement.Application.Dto;
using CustomerManagement.Application.Features.Exceptions;
using CustomerManagement.Application.Services;
using CustomerManagement.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.Application.Features.AddCustomer;

public sealed class AddCustomerHandler : IRequestHandler<AddCustomerCommand, CustomerDto>
{
    private readonly ICustomerService _service;
    private readonly IMapper _mapper;
    private readonly ILogger<AddCustomerHandler> _logger;

    public AddCustomerHandler(ICustomerService service, IMapper mapper, ILogger<AddCustomerHandler> logger)
    {
        _service = service;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CustomerDto> Handle(AddCustomerCommand request, CancellationToken ct)
    {
        _logger.LogInformation("Handling AddCustomerCommand");

        // Check if customer already exists by Firstname, Surname, DateOfBirth and type
        var allCustomers = await _service.GetAllAsync(ct);

        var exists = allCustomers.Any(c =>
            c.Firstname.Equals(request.Request.Firstname, StringComparison.OrdinalIgnoreCase) &&
            c.Surname.Equals(request.Request.Surname, StringComparison.OrdinalIgnoreCase) &&
            c.Type.Equals(request.Request.Type) &&
            c.DateOfBirth == request.Request.DateOfBirth);

        if (exists)
        {
            _logger.LogWarning("Customer already exists: {Firstname} {Surname} {DateOfBirth}", request.Request.Firstname, request.Request.Surname, request.Request.DateOfBirth);
            throw new CustomerAlreadyExistsException("Customer already exists.");
        }

        var entity = _mapper.Map<Customer>(request.Request);
        var created = await _service.AddAsync(entity, ct);
        return _mapper.Map<CustomerDto>(created);
    }
}
