using License.Domain.ValueObjects;

namespace License.Dtos;

public record LicenseDto(
    Guid Id,
    Guid? OwnerId,
    string Name,
    DateTime ValidFrom,
    DateTime ValidTo,
    IReadOnlyList<Key> Keys
);
