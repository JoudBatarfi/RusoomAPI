using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rusoom.Migrations
{
    /// <inheritdoc />
    public partial class RenameAspNetUsersToParent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Child_AspNetUsers_DeletedBy",
                schema: "children",
                table: "Child");

            migrationBuilder.DropForeignKey(
                name: "FK_ChildAccess_AspNetUsers_ParentId",
                schema: "children",
                table: "ChildAccess");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentPolicyAcceptances_AspNetUsers_ParentId",
                schema: "identity",
                table: "ParentPolicyAcceptances");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_AspNetUsers_ParentId",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                schema: "identity",
                table: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "identity",
                newName: "Parent",
                newSchema: "identity");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Parent",
                schema: "identity",
                table: "Parent",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_Parent_UserId",
                schema: "identity",
                table: "AspNetUserClaims",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "Parent",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_Parent_UserId",
                schema: "identity",
                table: "AspNetUserLogins",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "Parent",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_Parent_UserId",
                schema: "identity",
                table: "AspNetUserTokens",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "Parent",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Child_Parent_DeletedBy",
                schema: "children",
                table: "Child",
                column: "DeletedBy",
                principalSchema: "identity",
                principalTable: "Parent",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ChildAccess_Parent_ParentId",
                schema: "children",
                table: "ChildAccess",
                column: "ParentId",
                principalSchema: "identity",
                principalTable: "Parent",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentPolicyAcceptances_Parent_ParentId",
                schema: "identity",
                table: "ParentPolicyAcceptances",
                column: "ParentId",
                principalSchema: "identity",
                principalTable: "Parent",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_Parent_ParentId",
                schema: "identity",
                table: "RefreshTokens",
                column: "ParentId",
                principalSchema: "identity",
                principalTable: "Parent",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_Parent_UserId",
                schema: "identity",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_Parent_UserId",
                schema: "identity",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_Parent_UserId",
                schema: "identity",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Child_Parent_DeletedBy",
                schema: "children",
                table: "Child");

            migrationBuilder.DropForeignKey(
                name: "FK_ChildAccess_Parent_ParentId",
                schema: "children",
                table: "ChildAccess");

            migrationBuilder.DropForeignKey(
                name: "FK_ParentPolicyAcceptances_Parent_ParentId",
                schema: "identity",
                table: "ParentPolicyAcceptances");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_Parent_ParentId",
                schema: "identity",
                table: "RefreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Parent",
                schema: "identity",
                table: "Parent");

            migrationBuilder.RenameTable(
                name: "Parent",
                schema: "identity",
                newName: "AspNetUsers",
                newSchema: "identity");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                schema: "identity",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserClaims",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserLogins",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                schema: "identity",
                table: "AspNetUserTokens",
                column: "UserId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Child_AspNetUsers_DeletedBy",
                schema: "children",
                table: "Child",
                column: "DeletedBy",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ChildAccess_AspNetUsers_ParentId",
                schema: "children",
                table: "ChildAccess",
                column: "ParentId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ParentPolicyAcceptances_AspNetUsers_ParentId",
                schema: "identity",
                table: "ParentPolicyAcceptances",
                column: "ParentId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_AspNetUsers_ParentId",
                schema: "identity",
                table: "RefreshTokens",
                column: "ParentId",
                principalSchema: "identity",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
