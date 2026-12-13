namespace Rusoom.Services.Authentication
{
    public interface IRegistrationOtpEmailSender
    {
        public Task<bool> SendOtpVerificationEmailAsync(string otp, string name, string email, CancellationToken cancellationToken);
    }
}
