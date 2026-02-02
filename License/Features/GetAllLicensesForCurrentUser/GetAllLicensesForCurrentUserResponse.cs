using License.Dtos;

namespace License.Features.GetAllLicensesForCurrentUser;

public record GetAllLicensesForCurrentUserResponse(IReadOnlyList<LicenseDto> Licenses);
