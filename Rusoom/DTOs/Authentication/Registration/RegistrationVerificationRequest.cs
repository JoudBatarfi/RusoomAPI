using System.ComponentModel.DataAnnotations;
using Rusoom.Constants;

namespace Rusoom.DTOs.Authentication.Registration
{
    public class RegistrationVerificationRequest
    {
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(ParentConstraints.MaxNameLength)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [MaxLength(ParentConstraints.MaxEmailLength)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required.")]
        [Length(ParentConstraints.MinUsernameLength, ParentConstraints.MaxUsernameLength)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;

        [Length(ParentConstraints.CountryCodeLength, ParentConstraints.CountryCodeLength)]
        public string? CountryCode { get; set; }

        [MaxLength(ParentConstraints.MaxTimezoneLength)]
        public string? Timezone { get; set; }

        [MaxLength(ParentConstraints.MaxLocaleLength)]
        public string? Locale { get; set; }

        [Required]
        public Guid? PrivacyPolicyId { get; set; }

        [Required]
        [AllowedValues(true)]
        public bool? IsPrivacyPolicyAccepted { get; set; }

        [Required]
        [MaxLength(PrivacyPolicyConstraints.MaxLocaleLength)]
        public string PrivacyPolicyLocale { get; set; } = string.Empty;
    }
}
