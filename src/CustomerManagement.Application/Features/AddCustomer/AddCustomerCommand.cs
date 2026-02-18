using CustomerManagement.Application.Dto;
using MediatR;

namespace CustomerManagement.Application.Features.AddCustomer;

public sealed record AddCustomerCommand(CreateCustomerRequest Request) : IRequest<CustomerDto>;
