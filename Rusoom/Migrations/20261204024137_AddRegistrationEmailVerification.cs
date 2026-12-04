using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rusoom.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationEmailVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RegistrationEmailVerifications",
                schema: "identity",
                columns: table => new
                {
                    RegistrationEmailVerificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    OtpHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    FailedAttempts = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ExpiresAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ConsumedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrationEmailVerifications", x => x.RegistrationEmailVerificationId);
                    table.CheckConstraint("CK_RegistrationEmailVerification_ConsumedNotBeforeCreated", "[ConsumedAtUtc] IS NULL OR [ConsumedAtUtc] >= [CreatedAtUtc]");
                    table.CheckConstraint("CK_RegistrationEmailVerification_ExpiresNotBeforeCreated", "[ExpiresAtUtc] > [CreatedAtUtc]");
                    table.CheckConstraint("CK_RegistrationEmailVerification_FailedAttempts", "[FailedAttempts] >= 0");
                    table.CheckConstraint("CK_RegistrationEmailVerification_OtpHashLength", "LEN([OtpHash]) = 64");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationEmailVerifications_Email",
                schema: "identity",
                table: "RegistrationEmailVerifications",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationEmailVerifications_ExpiresAtUtc",
                schema: "identity",
                table: "RegistrationEmailVerifications",
                column: "ExpiresAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrationEmailVerifications",
                schema: "identity");
        }
    }
}
