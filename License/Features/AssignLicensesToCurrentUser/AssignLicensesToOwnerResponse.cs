namespace License.Features.AssignLicensesToCurrentUser;

public record AssignLicensesToOwnerResponse(IReadOnlyList<Guid> LicenseIds);
