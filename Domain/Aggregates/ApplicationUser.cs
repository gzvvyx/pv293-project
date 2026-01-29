using Microsoft.AspNetCore.Identity;

namespace Domain.Aggregates;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public DateTime MembershipDate { get; set; }

    public string FullName => $"{FirstName} {LastName}";

    public List<License.License> Licenses { get; set; }
}
