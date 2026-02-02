using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.ObtainKey;

public class ObtainKeyCommand : ICommand<ObtainKeyResponse>
{
    public required Guid LicenseId { get; set; }
}

public class ObtainKeyCommandHandler(IRepository<Domain.Aggregates.License> licenseRepository)
    : ICommandHandler<ObtainKeyCommand, ObtainKeyResponse>
{
    public async Task<ObtainKeyResponse> Handle(
        ObtainKeyCommand request,
        CancellationToken cancellationToken
    )
    {
        var random = new Random();
        var chance = random.NextDouble();

        // Simulate external service call with 80% success rate
        // In a real implementation there would be HTTP retry mechanism implemented
        if (chance < 0.8)
        {
            const string key = "EXTERNAL-SAMPLE-KEY-1234";
            var license = await licenseRepository.GetByIdAsync(request.LicenseId);
            if (license == null)
                throw new EntityNotFoundException(
                    nameof(Domain.Aggregates.License),
                    request.LicenseId
                );

            license.KeyFromString(key);
            license.RaiseKeyObtainedFromPublisher();
        }
        else
        {
            throw new ExternalServiceFailedException(
                "External publisher service failed to obtain license key."
            );
        }

        return new ObtainKeyResponse();
    }
}
