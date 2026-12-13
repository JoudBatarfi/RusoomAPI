namespace Rusoom.DTOs.Authentication.Registration
{
    public class RegistrationVerificationResponse
    {
        
        public required Guid RegistrationEmailVerificationId { get; init; }
        public required DateTimeOffset ExpiresAtUtc { get; init; }
    }
}
