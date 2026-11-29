using System.ComponentModel.DataAnnotations;

namespace DomainLayer;

public sealed class CustomerGridDto
{ 
    public string Id { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string? Phone { get; set; } = default!;

    public string? Address { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = default!;

}
public sealed class CustomerDetailDto : InputVersionField
{
    public string Id { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string? Phone { get; set; } = default!;

    public string? Address { get; set; } = default!;

    public string? Notes { get; set; } = default!;
}
public sealed class CustomerCreateDto
{

    public string Name { get; set; } = default!;

    public string Phone { get; set; } = default!;

     public string? Address { get; set; } = default!;

    public string? Notes { get; set; } = default!;
}

public sealed class CustomerUpdateDto 
{
    public string Id { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string Phone { get; set; } = default!;

    public string? Address { get; set; } = default!;

    public string? Notes { get; set; } = default!;
}