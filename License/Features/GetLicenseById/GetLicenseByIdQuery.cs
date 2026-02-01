using License.Dtos;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.GetLicenseById;

public record GetLicenseByIdQuery(Guid LicenseId) : IQuery<GetLicenseByIdResponse>;

public class GetLicenseByIdQueryHandler(IRepository<Domain.Aggregates.License> licenseRepository)
    : IQueryHandler<GetLicenseByIdQuery, GetLicenseByIdResponse>
{
    public async Task<GetLicenseByIdResponse> Handle(
        GetLicenseByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var license = await licenseRepository.GetByIdAsync(request.LicenseId);
        if (license == null)
            throw new EntityNotFoundException(nameof(Domain.Aggregates.License), request.LicenseId);

        return new GetLicenseByIdResponse(
            new LicenseDto(
                license.Id,
                license.OwnerId,
                license.Name,
                license.ValidFrom,
                license.ValidTo,
                license.Keys
            )
        );
    }
}
