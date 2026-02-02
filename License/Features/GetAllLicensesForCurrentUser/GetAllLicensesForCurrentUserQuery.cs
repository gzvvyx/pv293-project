using Ardalis.Specification;
using License.Dtos;
using Shared.Core.Domain;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace License.Features.GetAllLicensesForCurrentUser;

public record GetAllLicensesForCurrentUserQuery : IQuery<GetAllLicensesForCurrentUserResponse>;

public class GetAllLicensesForCurrentUserQueryHandler(
    IRepository<Domain.Aggregates.License> licenseRepository,
    ICurrentUser currentUser
) : IQueryHandler<GetAllLicensesForCurrentUserQuery, GetAllLicensesForCurrentUserResponse>
{
    public async Task<GetAllLicensesForCurrentUserResponse> Handle(
        GetAllLicensesForCurrentUserQuery request,
        CancellationToken cancellationToken
    )
    {
        var specification = new GetAllLicensesForCurrentUserSpecification(currentUser.UserId);
        var licenses = await licenseRepository.ListAsync(specification, cancellationToken);

        var response = new GetAllLicensesForCurrentUserResponse(licenses.ToList());
        return response;
    }

    private sealed class GetAllLicensesForCurrentUserSpecification
        : Specification<Domain.Aggregates.License, LicenseDto>
    {
        public GetAllLicensesForCurrentUserSpecification(Guid currentUserId)
        {
            Query
                .AsNoTracking()
                .Where(license => license.OwnerId == currentUserId)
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
