using System.ComponentModel;
using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Aggregates;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public Guid BasketId { get; set; } = Guid.NewGuid();

    public string FullName => $"{FirstName} {LastName}";
}
