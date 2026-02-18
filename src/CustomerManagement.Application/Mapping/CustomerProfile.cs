using AutoMapper;
using CustomerManagement.Application.Dto;
using CustomerManagement.Domain.Entities;

namespace CustomerManagement.Application.Mapping;

public sealed class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<CreateCustomerRequest, Customer>()
            .ForMember(d => d.Id, opt => opt.MapFrom(_ => Guid.NewGuid()));

        CreateMap<Customer, CustomerDto>();
    }
}
