using License.Dtos;

namespace License.Features.GetAllLicenses;

public record GetAllLicensesResponse(IReadOnlyList<LicenseDto> Licenses);
