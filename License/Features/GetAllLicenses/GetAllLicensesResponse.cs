namespace License.Features.GetAllLicenses;

public record GetAllLicensesResponse(IReadOnlyList<LicenseDto> Licenses);

public record LicenseDto(
    Guid Id,
    Guid? OwnerId,
    string Name,
    DateTime ValidFrom,
    DateTime ValidTo
);
