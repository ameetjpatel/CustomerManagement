using AutoMapper;
using CustomerManagement.Application.Dto;
using CustomerManagement.Application.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.Application.Features.ListCustomers;

public sealed class ListCustomersHandler : IRequestHandler<ListCustomersQuery, IReadOnlyList<CustomerDto>>
{
    private readonly ICustomerService _service;
    private readonly IMapper _mapper;
    private readonly ILogger<ListCustomersHandler> _logger;

    public ListCustomersHandler(ICustomerService service, IMapper mapper, ILogger<ListCustomersHandler> logger)
    {
        _service = service;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CustomerDto>> Handle(ListCustomersQuery request, CancellationToken ct)
    {
        _logger.LogInformation("Handling ListCustomersQuery");
        var customers = await _service.GetAllAsync(ct);
        return customers.Select(c => _mapper.Map<CustomerDto>(c)).ToList();
    }
}
