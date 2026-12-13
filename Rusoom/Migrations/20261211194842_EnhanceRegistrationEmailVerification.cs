using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rusoom.Migrations
{
    /// <inheritdoc />
    public partial class EnhanceRegistrationEmailVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegistrationEmailVerifications_Email",
                schema: "identity",
                table: "RegistrationEmailVerifications");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "InvalidatedAtUtc",
                schema: "identity",
                table: "RegistrationEmailVerifications",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NormalizedEmail",
                schema: "identity",
                table: "RegistrationEmailVerifications",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationEmailVerifications_NormalizedEmail",
                schema: "identity",
                table: "RegistrationEmailVerifications",
                column: "NormalizedEmail",
                unique: true,
                filter: "[ConsumedAtUtc] IS NULL AND [InvalidatedAtUtc] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationEmailVerifications_NormalizedEmail_CreatedAtUtc",
                schema: "identity",
                table: "RegistrationEmailVerifications",
                columns: new[] { "NormalizedEmail", "CreatedAtUtc" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_RegistrationEmailVerification_InvalidatedNotBeforeCreated",
                schema: "identity",
                table: "RegistrationEmailVerifications",
                sql: "[InvalidatedAtUtc] IS NULL OR [InvalidatedAtUtc] >= [CreatedAtUtc]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegistrationEmailVerifications_NormalizedEmail",
                schema: "identity",
                table: "RegistrationEmailVerifications");

            migrationBuilder.DropIndex(
                name: "IX_RegistrationEmailVerifications_NormalizedEmail_CreatedAtUtc",
                schema: "identity",
                table: "RegistrationEmailVerifications");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RegistrationEmailVerification_InvalidatedNotBeforeCreated",
                schema: "identity",
                table: "RegistrationEmailVerifications");

            migrationBuilder.DropColumn(
                name: "InvalidatedAtUtc",
                schema: "identity",
                table: "RegistrationEmailVerifications");

            migrationBuilder.DropColumn(
                name: "NormalizedEmail",
                schema: "identity",
                table: "RegistrationEmailVerifications");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrationEmailVerifications_Email",
                schema: "identity",
                table: "RegistrationEmailVerifications",
                column: "Email");
        }
    }
}
