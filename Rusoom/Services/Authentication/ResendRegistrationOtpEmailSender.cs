using Resend;
using Rusoom.Constants;

    namespace Rusoom.Services.Authentication
{
    public class ResendRegistrationOtpEmailSender : IRegistrationOtpEmailSender
    {

        private readonly IResend _resend;
        private readonly ILogger<ResendRegistrationOtpEmailSender> _logger;

        public ResendRegistrationOtpEmailSender(IResend resend, ILogger<ResendRegistrationOtpEmailSender> logger)
        {
            _resend = resend;
            _logger = logger;
        }


        public async Task<bool> SendOtpVerificationEmailAsync(string otp, string name, string email, CancellationToken cancellationToken)
        {
            var message = new EmailMessage();
            message.From = "Rusoom | رُسوم <onboarding@resend.dev>";
            message.To.Add(email);
            message.Subject = "Rusoom - Your verification code";
            message.TextBody = $"""
                Hello {name},
                
                Your Rusoom verification code is:
                
                
                {otp}
                

                This code is valid for {ParentConstraints.OtpValidityMinutes} minutes.
                
                If you did not request this code, please ignore this email.
                
                Rusoom Team
                """;

            try {
                await _resend.EmailSendAsync(message, cancellationToken);
                return true;
            } catch (ResendException ex) {
                _logger.LogError("OTP email sending failed. Error type: {Error_Type}", ex.ErrorType);
                return false;
            }
        }
        

    }

}
