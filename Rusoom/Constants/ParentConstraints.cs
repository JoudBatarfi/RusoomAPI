namespace Rusoom.Constants
{
    public static class ParentConstraints
    {
        // Validation
        public const int MaxNameLength = 50;
        public const int MaxEmailLength = 256;
        public const int MaxUsernameLength = 30;
        public const int MinUsernameLength = 3;
        public const int CountryCodeLength = 2;
        public const int MaxTimezoneLength = 100;
        public const int MaxLocaleLength = 64;
        public const int MinPasswordLength = 15;


        // RegistrationEmailVerification
        public const int OtpValidityMinutes = 5;
        public const int OtpResendCooldownMinutes = 2;
        public const int OtpResendLimitMinutes = 15;
        public const int OtpResendRecordsLimit = 3;
    }
}
