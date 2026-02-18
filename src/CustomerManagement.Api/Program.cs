using CustomerManagement.Application.Behaviors;
using CustomerManagement.Application.Mapping;
using CustomerManagement.Application.Services;
using CustomerManagement.Infrastructure.Persistence;
using CustomerManagement.Infrastructure.Repositories;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

// NLog
builder.Logging.ClearProviders();
builder.Host.UseNLog();

// Controllers + JSON (System.Text.Json default)
// (DateOnly is supported in .NET 8; Swagger also works out of the box)
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core InMemory
builder.Services.AddDbContext<CustomerDbContext>(opt => opt.UseInMemoryDatabase("CustomersDb"));

// Repository + Service
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(CustomerProfile).Assembly);

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CustomerProfile).Assembly));

// FluentValidation validators from Application assembly
builder.Services.AddValidatorsFromAssembly(typeof(CustomerProfile).Assembly);

// MediatR pipeline validation
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

// Make Program visible to tests
public partial class Program { }
