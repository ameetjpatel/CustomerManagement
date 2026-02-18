namespace CustomerManagement.Domain.Entities;

public sealed class Customer
{
    public Guid Id { get; set; }
    public required string Firstname { get; set; }
    public required string Surname { get; set; }
    public string? MiddleName { get; set; }
    public required DateOnly DateOfBirth { get; set; }
    public required string Email { get; set; }
    public required CustomerType Type { get; set; }
}
