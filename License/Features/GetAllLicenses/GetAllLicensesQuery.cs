using Ardalis.Specification;
using License.Dtos;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace License.Features.GetAllLicenses;

public record GetAllLicensesQuery : IQuery<GetAllLicensesResponse>;

public class GetAllLicensesQueryHandler(IRepository<Domain.Aggregates.License> licenseRepository)
    : IQueryHandler<GetAllLicensesQuery, GetAllLicensesResponse>
{
    public async Task<GetAllLicensesResponse> Handle(
        GetAllLicensesQuery request,
        CancellationToken cancellationToken
    )
    {
        var specification = new GetAllLicensesSpecification();
        var licenses = await licenseRepository.ListAsync(specification, cancellationToken);

        var response = new GetAllLicensesResponse(licenses.ToList());
        return response;
    }

    private sealed class GetAllLicensesSpecification
        : Specification<Domain.Aggregates.License, LicenseDto>
    {
        public GetAllLicensesSpecification()
        {
            Query
                .AsNoTracking()
                .Select(license => new LicenseDto(
                    license.Id,
                    license.OwnerId,
                    license.Name,
                    license.ValidFrom,
                    license.ValidTo,
                    license.Keys
                ));
        }
    }
}
