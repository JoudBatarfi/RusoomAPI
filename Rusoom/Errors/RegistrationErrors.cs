using Rusoom.Common.Results;
using Rusoom.Constants;

namespace Rusoom.Errors
{
    public static class RegistrationErrors
    {
        public static readonly Error EmailAlreadyExists = new ("Registration.EmailAlreadyExists", "This email is already registered.", ErrorType.Conflict);
        public static readonly Error UsernameAlreadyExists = new ("Registration.UsernameAlreadyExists", "This username is already taken.", ErrorType.Conflict);
        public static readonly Error ValidationFailed = new ("Registration.ValidationFailed", "Unable to validate registration details. Please review your information and try again.", ErrorType.Validation);
        public static readonly Error PasswordTooShort = new ("Registration.PasswordTooShort", $"Password must be at least {ParentConstraints.MinPasswordLength} characters long.", ErrorType.Validation);
        public static readonly Error InvalidUsername = new ("Registration.InvalidUsername", "Username contains invalid characters.", ErrorType.Validation);
        public static readonly Error InvalidEmail = new ("Registration.InvalidEmail", "Email address is invalid.", ErrorType.Validation);
        public static readonly Error PrivacyPolicyNotCurrent = new ("Registration.PrivacyPolicyNotCurrent", "Please review and accept the latest privacy policy.", ErrorType.Conflict);
        public static readonly Error PrivacyPolicyNotFound = new ("Registration.PrivacyPolicyNotFound", "The specified privacy policy was not found.", ErrorType.Validation);
        public static readonly Error PrivacyPolicyTranslationNotFound = new ("Registration.PrivacyPolicyTranslationNotFound", "The specified privacy policy translation was not found.", ErrorType.Validation);
        public static readonly Error PrivacyPolicyRequired = new ("Registration.PrivacyPolicyRequired", "A privacy policy must be specified.", ErrorType.Validation);
        public static readonly Error OtpEmailSendingFailed = new ("Registration.OtpEmailSendingFailed", "Unable to send the verification code. Please try again.", ErrorType.Failure);
        public static readonly Error OtpResendTooSoon = new("Registration.OtpResendTooSoon", $"Please wait at least {ParentConstraints.OtpResendCooldownMinutes} minutes between verification code requests.", ErrorType.TooManyRequests);
        public static readonly Error OtpIssuanceLimitExceeded = new ("Registration.OtpIssuanceLimitExceeded", "You have reached the maximum number of verification code requests. Please try again later.", ErrorType.TooManyRequests);
    }
}
