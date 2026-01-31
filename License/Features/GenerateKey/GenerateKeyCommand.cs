using Shared.Core.Domain.CQRS;
using Shared.Core.Domain.Repositories;

namespace License.Features.GenerateKey;

public class GenerateKeyCommand : ICommand<GenerateKeyResponse>
{
    public Guid LicenseId { get; set; }
}

public class GenerateKeyCommandHandler(IRepository<Domain.Aggregates.License> licenseRepository)
    : ICommandHandler<GenerateKeyCommand, GenerateKeyResponse>
{
    public async Task<GenerateKeyResponse> Handle(GenerateKeyCommand request, CancellationToken cancellationToken)
    {
        var license = await licenseRepository.GetByIdAsync(request.LicenseId);
        var generatedKeyId = license.GenerateKey();

        var response = new GenerateKeyResponse(generatedKeyId);
        return response;
    }
}
