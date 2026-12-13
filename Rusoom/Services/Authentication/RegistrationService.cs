using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rusoom.Common.Results;
using Rusoom.Constants;
using Rusoom.DTOs.Authentication.Registration;
using Rusoom.Entities.Identity;
using Rusoom.Errors;
using Rusoom.Infrastructure.Data;
using System.Security.Cryptography;
using System.Text;
using System.Data;

namespace Rusoom.Services.Authentication
{
    public class RegistrationService : IRegistrationService
    {
        private readonly RusoomDbContext _rusoomDbContext;
        private readonly UserManager<Parent> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IRegistrationOtpEmailSender _registrationOtpEmailSender;
        public RegistrationService(RusoomDbContext rusoomDbContext, UserManager<Parent> userManager, IConfiguration configuration, IRegistrationOtpEmailSender registrationOtpEmailSender)
        {
            _rusoomDbContext = rusoomDbContext;
            _userManager = userManager;
            _configuration = configuration;
            _registrationOtpEmailSender = registrationOtpEmailSender;
        }
        
        public async Task<Result<RegistrationVerificationResponse>> RequestRegistrationVerificationAsync(RegistrationVerificationRequest request, CancellationToken cancellationToken)
        {
            // Vaidate email, username, password
            Error? error = await ValidateRegistrationAsync(request.Email, request.Username, request.Password);
            if (error != null)
            {
                return Result<RegistrationVerificationResponse>.Fail(error);
            }

            // Vaidate privacy policy
            if (!request.PrivacyPolicyId.HasValue)
            {
                return Result<RegistrationVerificationResponse>.Fail(RegistrationErrors.PrivacyPolicyRequired);
            }

            // Vaidate privacy policy
            error = await ValidatePrivacyPolicyAsync(request.PrivacyPolicyId.Value, request.PrivacyPolicyLocale, cancellationToken);
            if (error != null)
            {
                return Result<RegistrationVerificationResponse>.Fail(error);
            }

            // Normalize Email
            var normalizedEmail = _userManager.NormalizeEmail(request.Email);

            string otp;
            RegistrationEmailVerification registrationEmailVerification;

            // Begin Transaction
            await using (var transaction = await _rusoomDbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken))
            {
                // Validate OTP Issuance
                error = await ValidateOtpIssuanceAsync(normalizedEmail, cancellationToken);

                if (error != null)
                {
                    return Result<RegistrationVerificationResponse>.Fail(error);
                }

                // Invalidate Previous Verification
                await InvalidatePreviousVerificationAsync(normalizedEmail, cancellationToken);

                // Generate OTP
                otp = GenerateOtp();

                // Hash OTP
                byte[] otpHash = HashOtpHMACSHA256(Encoding.UTF8.GetBytes(otp));

                // Create RegistrationEmailVerification
                registrationEmailVerification = await CreateRegistrationVerificationAsync(request.Email, otpHash, normalizedEmail, cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }

                // Send OTP Verification Email
                var emailSent = await _registrationOtpEmailSender.SendOtpVerificationEmailAsync(otp, request.Name, request.Email, cancellationToken);

                if (!emailSent)
                {
                registrationEmailVerification.InvalidatedAtUtc = DateTimeOffset.UtcNow;
                await _rusoomDbContext.SaveChangesAsync(cancellationToken);
                return Result<RegistrationVerificationResponse>.Fail(RegistrationErrors.OtpEmailSendingFailed);
                }

            
            // Create RegistrationVerificationResponse
            var registrationVerificationResponse = new RegistrationVerificationResponse
            {
                RegistrationEmailVerificationId = registrationEmailVerification.RegistrationEmailVerificationId,
                ExpiresAtUtc = registrationEmailVerification.ExpiresAtUtc
            };
            return Result<RegistrationVerificationResponse>.Ok(registrationVerificationResponse);
        }


        private async Task<Error?> ValidateRegistrationAsync(string email, string username, string password)
        {

            Parent parent = new Parent
            {
                Email = email,
                UserName = username,
            };

            foreach(var validator in _userManager.UserValidators)
            {
                IdentityResult result = await validator.ValidateAsync(_userManager, parent);
                if (!result.Succeeded)
                {
                    IdentityError? error = result.Errors.FirstOrDefault();
                    return MapIdentityError(error);
                }
            }

            foreach(var validator in _userManager.PasswordValidators)
            {
                IdentityResult result = await validator.ValidateAsync(_userManager, parent, password);
                if (!result.Succeeded)
                {
                    IdentityError? error = result.Errors.FirstOrDefault();
                    return MapIdentityError(error);
                }
            }
            return null;
        }
        private async Task<Error?> ValidatePrivacyPolicyAsync(Guid privacyPolicyId, string privacyPolicyLocale, CancellationToken cancellationToken)
        {
            var privacyPolicy = await _rusoomDbContext.PrivacyPolicies
                        .FirstOrDefaultAsync(policy => policy.PrivacyPolicyId == privacyPolicyId, cancellationToken);
            
            if (privacyPolicy == null)
            {
                return RegistrationErrors.PrivacyPolicyNotFound;
            }
            
            if (!privacyPolicy.IsCurrent)
            {
                return RegistrationErrors.PrivacyPolicyNotCurrent;
            }

            var translationExists = await _rusoomDbContext.PrivacyPolicyTranslations
                .AnyAsync(policyTranslation => policyTranslation.PrivacyPolicyId == privacyPolicyId
                && policyTranslation.Locale == privacyPolicyLocale, cancellationToken);

            if (!translationExists)
            {
                return RegistrationErrors.PrivacyPolicyTranslationNotFound;
            }
            return null;
        }

        private static Error MapIdentityError(IdentityError? error)
        {
            
            return error?.Code switch
            {
                "DuplicateEmail" => RegistrationErrors.EmailAlreadyExists,
                "InvalidEmail" => RegistrationErrors.InvalidEmail,
                "DuplicateUserName" => RegistrationErrors.UsernameAlreadyExists,
                "InvalidUserName" => RegistrationErrors.InvalidUsername,
                "PasswordTooShort" => RegistrationErrors.PasswordTooShort,
                _ => RegistrationErrors.ValidationFailed
            };
        }

        private async Task<Error?> ValidateOtpIssuanceAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            // Cooldown
            DateTimeOffset? latestIssuance = await _rusoomDbContext.RegistrationEmailVerifications
                                    .Where(registrationEmailVerification => registrationEmailVerification.NormalizedEmail == normalizedEmail)
                                    .OrderByDescending(registrationEmailVerification => registrationEmailVerification.CreatedAtUtc)
                                    .Select(registrationEmailVerification => (DateTimeOffset?)registrationEmailVerification.CreatedAtUtc)
                                    .FirstOrDefaultAsync(cancellationToken);

            DateTimeOffset nowUtc = DateTimeOffset.UtcNow;

            if (latestIssuance != null && nowUtc < latestIssuance.Value.AddMinutes(ParentConstraints.OtpResendCooldownMinutes))
            {
                return RegistrationErrors.OtpResendTooSoon;
            }

            if (latestIssuance == null)
            {
                return null;
            }

            DateTimeOffset issuanceWindowStartUtc = nowUtc.AddMinutes(-ParentConstraints.OtpResendLimitMinutes);
            int registrationEmailVerificationCount = await _rusoomDbContext.RegistrationEmailVerifications
                                               .Where(registrationEmailVerification => registrationEmailVerification.NormalizedEmail == normalizedEmail && registrationEmailVerification.CreatedAtUtc > issuanceWindowStartUtc)
                                               .CountAsync(cancellationToken);

            if (registrationEmailVerificationCount >= ParentConstraints.OtpResendRecordsLimit)
            {
                return RegistrationErrors.OtpIssuanceLimitExceeded;
            }

            return null;
        }

        private async Task InvalidatePreviousVerificationAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            RegistrationEmailVerification? registrationEmailVerification = await _rusoomDbContext.RegistrationEmailVerifications
                .Where(registrationEmailVerification => registrationEmailVerification.NormalizedEmail == normalizedEmail
                && registrationEmailVerification.ConsumedAtUtc == null
                && registrationEmailVerification.InvalidatedAtUtc == null)
                .FirstOrDefaultAsync(cancellationToken);

            if (registrationEmailVerification != null)
            {
                registrationEmailVerification.InvalidatedAtUtc = DateTimeOffset.UtcNow;
                await _rusoomDbContext.SaveChangesAsync(cancellationToken);
            }
        }

        private static string GenerateOtp()
        {
            var otp = RandomNumberGenerator.GetInt32(1000000);
            return otp.ToString("D6");
        }

        private byte[] HashOtpHMACSHA256(byte[] otp)
        {
            string? key = _configuration["Authentication:Registration:OtpHmacKey"];

            if (String.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("Registration OTP HMAC key is not configured.");

            byte[] byteKey = Convert.FromBase64String(key);
            return HMACSHA256.HashData(byteKey, otp);
        }

        private async Task<RegistrationEmailVerification> CreateRegistrationVerificationAsync(string email, byte[] otpHash, string normalizedEmail, CancellationToken cancellationToken)
        {
            var now = DateTimeOffset.UtcNow;
            var registrationEmailVerification = new RegistrationEmailVerification
            {
                RegistrationEmailVerificationId = Guid.NewGuid(),
                Email = email,
                NormalizedEmail = normalizedEmail,
                OtpHash = Convert.ToHexString(otpHash),
                FailedAttempts = 0,
                CreatedAtUtc = now,
                ExpiresAtUtc = now.AddMinutes(ParentConstraints.OtpValidityMinutes)
            };

            _rusoomDbContext.RegistrationEmailVerifications.Add(registrationEmailVerification);

            await _rusoomDbContext.SaveChangesAsync(cancellationToken);

            return registrationEmailVerification;
        }
    }
}
