namespace Rusoom.Entities.Identity
{
    public class RegistrationEmailVerification
    {
        public Guid RegistrationEmailVerificationId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string NormalizedEmail { get; set; } = string.Empty;
        public string OtpHash { get; set; } = string.Empty;
        public int FailedAttempts { get; set; } = 0;
        public DateTimeOffset CreatedAtUtc { get; set; }
        public DateTimeOffset ExpiresAtUtc { get; set; }
        public DateTimeOffset? ConsumedAtUtc { get; set; }
        public DateTimeOffset? InvalidatedAtUtc { get; set; }
    }
}
