using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IdentityServer.Data.Migrations
{
    /// <inheritdoc />
    public partial class OpenIddictDbSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "openIddictEntityFrameworkCoreApplications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientSecret = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JsonWebKeySet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Permissions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostLogoutRedirectUris = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RedirectUris = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Requirements = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Settings = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_openIddictEntityFrameworkCoreApplications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "openIddictEntityFrameworkCoreScopes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ConcurrencyToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Descriptions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Resources = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_openIddictEntityFrameworkCoreScopes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "openIddictEntityFrameworkCoreAuthorizations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ConcurrencyToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Scopes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_openIddictEntityFrameworkCoreAuthorizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_openIddictEntityFrameworkCoreAuthorizations_openIddictEntityFrameworkCoreApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "openIddictEntityFrameworkCoreApplications",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "openIddictEntityFrameworkCoreTokens",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AuthorizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ConcurrencyToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RedemptionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_openIddictEntityFrameworkCoreTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_openIddictEntityFrameworkCoreTokens_openIddictEntityFrameworkCoreApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "openIddictEntityFrameworkCoreApplications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_openIddictEntityFrameworkCoreTokens_openIddictEntityFrameworkCoreAuthorizations_AuthorizationId",
                        column: x => x.AuthorizationId,
                        principalTable: "openIddictEntityFrameworkCoreAuthorizations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_openIddictEntityFrameworkCoreAuthorizations_ApplicationId",
                table: "openIddictEntityFrameworkCoreAuthorizations",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_openIddictEntityFrameworkCoreTokens_ApplicationId",
                table: "openIddictEntityFrameworkCoreTokens",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_openIddictEntityFrameworkCoreTokens_AuthorizationId",
                table: "openIddictEntityFrameworkCoreTokens",
                column: "AuthorizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "openIddictEntityFrameworkCoreScopes");

            migrationBuilder.DropTable(
                name: "openIddictEntityFrameworkCoreTokens");

            migrationBuilder.DropTable(
                name: "openIddictEntityFrameworkCoreAuthorizations");

            migrationBuilder.DropTable(
                name: "openIddictEntityFrameworkCoreApplications");
        }
    }
}
