using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Rusoom.Constants;
using Rusoom.Entities.Children;
using Rusoom.Entities.Identity;
using System.Net;

namespace Rusoom.Infrastructure.Data
{
    public class RusoomDbContext : IdentityUserContext<Parent, Guid>
    {
        public RusoomDbContext(DbContextOptions<RusoomDbContext> options)
        : base(options)
        { }

        public DbSet<Child> Children => Set<Child>();
        public DbSet<ChildAccess> ChildAccesses => Set<ChildAccess>();
        public DbSet<PrivacyPolicy> PrivacyPolicies => Set<PrivacyPolicy>();
        public DbSet<PrivacyPolicyTranslation> PrivacyPolicyTranslations => Set<PrivacyPolicyTranslation>();
        public DbSet<ParentPolicyAcceptance> ParentPolicyAcceptances => Set<ParentPolicyAcceptance>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<RegistrationEmailVerification> RegistrationEmailVerifications => Set<RegistrationEmailVerification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("identity");

            // ChildAccess
            modelBuilder.Entity<ChildAccess>().ToTable(
                "ChildAccess",
                "children",
                table => {
                    table.HasCheckConstraint(
                        "CK_ChildAccess_Role",
                        "[Role] IN (N'Owner', N'Collaborator')");


                    table.HasCheckConstraint(
                        "CK_ChildAccess_CollaboratorDisplayLabel",
                        "[Role] = N'Owner' OR [DisplayLabel] IS NOT NULL");
                }
                );

            modelBuilder.Entity<ChildAccess>()
                .HasOne<Child>()
                .WithMany()
                .HasForeignKey(childAccess => childAccess.ChildId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChildAccess>()
                .HasOne<Parent>()
                .WithMany()
                .HasForeignKey(childAccess => childAccess.ParentId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ChildAccess>()
                .HasIndex(childAccess => new { childAccess.ParentId, childAccess.ChildId })
                .IsUnique();

            modelBuilder.Entity<ChildAccess>()
                .Property(childAccess => childAccess.Role)
                .HasConversion<string>()
                .HasMaxLength(12);

            modelBuilder.Entity<ChildAccess>()
                .HasIndex(childAccess => childAccess.ChildId)
                .IsUnique()
                .HasFilter("[Role] = N'Owner'");

            modelBuilder.Entity<ChildAccess>()
                .Property(childAccess => childAccess.DisplayLabel)
                .HasMaxLength(50);


            // Child
            modelBuilder.Entity<Child>().ToTable(
               "Child",
               "children",
               table => table.HasCheckConstraint(
                   "CK_Child_BirthMonth",
                   "[BirthMonth] BETWEEN 1 AND 12"
                   )
               );

            modelBuilder.Entity<Child>()
                .HasOne<Parent>()
                .WithMany()
                .HasForeignKey(child => child.DeletedBy)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Child>()
                .Property(child => child.DisplayName)
                .HasMaxLength(50);

            // Parent
            modelBuilder.Entity<Parent>().ToTable(
                "Parent",
                "identity")
                .HasIndex(parent => parent.NormalizedEmail)
                .IsUnique();

            modelBuilder.Entity<Parent>()
                .Property(parent => parent.Name)
                .HasMaxLength(ParentConstraints.MaxNameLength);

            modelBuilder.Entity<Parent>()
                .Property(parent => parent.CountryCode)
                .HasMaxLength(ParentConstraints.CountryCodeLength);

            modelBuilder.Entity<Parent>()
                .Property(parent => parent.Timezone)
                .HasMaxLength(ParentConstraints.MaxTimezoneLength);

            modelBuilder.Entity<Parent>()
                .Property(parent => parent.Locale)
                .HasMaxLength(ParentConstraints.MaxLocaleLength);

            // PrivacyPolicy
            modelBuilder.Entity<PrivacyPolicy>()
                .HasIndex(privacyPolicy => privacyPolicy.Version)
                .IsUnique();

            modelBuilder.Entity<PrivacyPolicy>()
                .HasIndex(privacyPolicy => privacyPolicy.IsCurrent)
                .IsUnique()
                .HasFilter("[IsCurrent] = 1");

            // PrivacyPolicyTranslation
            modelBuilder.Entity<PrivacyPolicyTranslation>()
                .HasOne<PrivacyPolicy>()
                .WithMany()
                .HasForeignKey(privacyPolicyTranslation => privacyPolicyTranslation.PrivacyPolicyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PrivacyPolicyTranslation>()
           .Property(privacyPolicyTranslation => privacyPolicyTranslation.ContentHash)
           .HasMaxLength(64);

            modelBuilder.Entity<PrivacyPolicyTranslation>()
                .ToTable(
                table => table.HasCheckConstraint(
                    "CK_PrivacyPolicyTranslation_ContentHashLength",
                    "LEN([ContentHash]) = 64"
                    ));

            modelBuilder.Entity<PrivacyPolicyTranslation>()
                .HasIndex(privacyPolicyTranslation => new { privacyPolicyTranslation.PrivacyPolicyId, privacyPolicyTranslation.Locale })
                .IsUnique();

            modelBuilder.Entity<PrivacyPolicyTranslation>()
                .Property(privacyPolicyTranslation => privacyPolicyTranslation.Locale)
                .HasMaxLength(PrivacyPolicyConstraints.MaxLocaleLength);

            // ParentPolicyAcceptance
            modelBuilder.Entity<ParentPolicyAcceptance>()
                .HasOne<Parent>()
                .WithMany()
                .HasForeignKey(parentPolicyAcceptance => parentPolicyAcceptance.ParentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ParentPolicyAcceptance>()
                .HasOne<PrivacyPolicy>()
                .WithMany()
                .HasForeignKey(parentPolicyAcceptance => parentPolicyAcceptance.PrivacyPolicyId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ParentPolicyAcceptance>()
                .HasIndex(parentPolicyAcceptance => new { parentPolicyAcceptance.ParentId, parentPolicyAcceptance.PrivacyPolicyId })
                .IsUnique();

            modelBuilder.Entity<ParentPolicyAcceptance>()
                .Property(parentPolicyAcceptance => parentPolicyAcceptance.Locale)
                .HasMaxLength(PrivacyPolicyConstraints.MaxLocaleLength);

            // RefreshToken
            modelBuilder.Entity<RefreshToken>()
                .HasOne<Parent>()
                .WithMany()
                .HasForeignKey(refreshToken => refreshToken.ParentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RefreshToken>()
              .HasOne<RefreshToken>()
              .WithOne()
              .HasForeignKey<RefreshToken>(refreshToken => refreshToken.ReplacedById)
              .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(refreshToken => refreshToken.TokenHash)
                .IsUnique();

            modelBuilder.Entity<RefreshToken>()
                .Property(refreshToken => refreshToken.TokenHash)
                .HasMaxLength(64);

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(refreshToken => refreshToken.FamilyId);

            modelBuilder.Entity<RefreshToken>()
                .Property(refreshToken => refreshToken.DeviceLabel)
                .HasMaxLength(100);

            modelBuilder.Entity<RefreshToken>()
                .ToTable(table =>
                {
                    table.HasCheckConstraint(
                        "CK_RefreshToken_ExpiresAfterCreated",
                        "[ExpiresAtUtc] > [CreatedAtUtc]"
                        );

                    table.HasCheckConstraint(
                        "CK_RefreshToken_RevokedNotBeforeCreated",
                        "[RevokedAtUtc] IS NULL OR [RevokedAtUtc] >= [CreatedAtUtc]"
                        );

                    table.HasCheckConstraint(
                        "CK_RefreshToken_NotReplacedBySelf",
                        "[ReplacedById] IS NULL OR [ReplacedById] <> [RefreshTokenId]"
                        );

                    table.HasCheckConstraint(
                        "CK_RefreshToken_TokenHashLength",
                        "LEN([TokenHash]) = 64"
                        );
                });

            // RegistrationEmailVerification
            modelBuilder.Entity<RegistrationEmailVerification>()
                .Property(registrationEmailVerification => registrationEmailVerification.Email)
                .HasMaxLength(256)
                .IsRequired();

            modelBuilder.Entity<RegistrationEmailVerification>()
                .Property(registrationEmailVerification => registrationEmailVerification.NormalizedEmail)
                .HasMaxLength(256)
                .IsRequired();

            modelBuilder.Entity<RegistrationEmailVerification>()
                .HasIndex(registrationEmailVerification => registrationEmailVerification.NormalizedEmail)
                .IsUnique()
                .HasFilter("[ConsumedAtUtc] IS NULL AND [InvalidatedAtUtc] IS NULL");

            modelBuilder.Entity<RegistrationEmailVerification>()
                .HasIndex(registrationEmailVerification => new { registrationEmailVerification.NormalizedEmail, registrationEmailVerification.CreatedAtUtc });

            modelBuilder.Entity<RegistrationEmailVerification>()
                .Property(registrationEmailVerification => registrationEmailVerification.OtpHash)
                .HasMaxLength(64)
                .IsRequired();

            modelBuilder.Entity<RegistrationEmailVerification>()
                .ToTable(
                table => {
                    table.HasCheckConstraint(
                    "CK_RegistrationEmailVerification_FailedAttempts",
                    "[FailedAttempts] >= 0"
                    );

                    table.HasCheckConstraint(
                        "CK_RegistrationEmailVerification_ExpiresNotBeforeCreated",
                        "[ExpiresAtUtc] > [CreatedAtUtc]"
                    );

                    table.HasCheckConstraint(
                        "CK_RegistrationEmailVerification_OtpHashLength",
                        "LEN([OtpHash]) = 64"
                    );

                    table.HasCheckConstraint(
                        "CK_RegistrationEmailVerification_ConsumedNotBeforeCreated",
                        "[ConsumedAtUtc] IS NULL OR [ConsumedAtUtc] >= [CreatedAtUtc]"
                    );

                    table.HasCheckConstraint(
                        "CK_RegistrationEmailVerification_InvalidatedNotBeforeCreated",
                        "[InvalidatedAtUtc] IS NULL OR [InvalidatedAtUtc] >= [CreatedAtUtc]"
                    );


                });

            modelBuilder.Entity<RegistrationEmailVerification>()
                .Property(registrationEmailVerification => registrationEmailVerification.FailedAttempts)
                .IsRequired();

            modelBuilder.Entity<RegistrationEmailVerification>()
                .Property(registrationEmailVerification => registrationEmailVerification.CreatedAtUtc)
                .IsRequired();

            modelBuilder.Entity<RegistrationEmailVerification>()
                .Property(registrationEmailVerification => registrationEmailVerification.ExpiresAtUtc)
                .IsRequired();

            modelBuilder.Entity<RegistrationEmailVerification>()
                .HasIndex(registrationEmailVerification => registrationEmailVerification.ExpiresAtUtc);
        }
    }



   
}