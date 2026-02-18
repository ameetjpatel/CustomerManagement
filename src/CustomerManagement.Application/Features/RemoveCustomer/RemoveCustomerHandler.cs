using CustomerManagement.Application.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CustomerManagement.Application.Features.RemoveCustomer;

public sealed class RemoveCustomerHandler : IRequestHandler<RemoveCustomerCommand, bool>
{
    private readonly ICustomerService _service;
    private readonly ILogger<RemoveCustomerHandler> _logger;

    public RemoveCustomerHandler(ICustomerService service, ILogger<RemoveCustomerHandler> logger)
    {
        _service = service;
        _logger = logger;
    }

    public async Task<bool> Handle(RemoveCustomerCommand request, CancellationToken ct)
    {
        _logger.LogInformation("Handling RemoveCustomerCommand for {CustomerId}", request.Id);
        return await _service.RemoveAsync(request.Id, ct);
    }
}
