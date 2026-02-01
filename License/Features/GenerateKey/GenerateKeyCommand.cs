using MediatR;
using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Exceptions;
using Shared.Core.Domain.Repositories;

namespace License.Features.GenerateKey;

public class GenerateKeyCommand : ICommand<GenerateKeyResponse>
{
    public required Guid LicenseId { get; set; }
}

public class GenerateKeyCommandHandler(
    IMediator mediator,
    IRepository<Domain.Aggregates.License> licenseRepository
) : ICommandHandler<GenerateKeyCommand, GenerateKeyResponse>
{
    public async Task<GenerateKeyResponse> Handle(
        GenerateKeyCommand request,
        CancellationToken cancellationToken
    )
    {
        var license = await licenseRepository.GetByIdAsync(request.LicenseId);
        if (license == null)
            throw new EntityNotFoundException(nameof(Domain.Aggregates.License), request.LicenseId);
        var generatedKeyId = license.GenerateKey();
        await licenseRepository.SaveChangesAsync(cancellationToken);

        var response = new GenerateKeyResponse(generatedKeyId);
        return response;
    }
}
