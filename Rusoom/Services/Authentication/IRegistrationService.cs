using Rusoom.Common.Results;
using Rusoom.DTOs.Authentication;
using Rusoom.DTOs.Authentication.Registration;

namespace Rusoom.Services.Authentication
{
    public interface IRegistrationService
    {
        public Task<Result<RegistrationVerificationResponse>> RequestRegistrationVerificationAsync(RegistrationVerificationRequest request, CancellationToken cancellationToken);
    }
}
