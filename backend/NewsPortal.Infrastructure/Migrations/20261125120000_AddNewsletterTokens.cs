using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using NewsPortal.Infrastructure.Persistence;

#nullable disable

namespace NewsPortal.Infrastructure.Migrations
{
    /// <summary>
    /// Adds the double opt-in columns of NewsletterSubscribers. The entity
    /// already had these properties, but no migration created the columns, so
    /// every newsletter query failed with "Invalid column name".
    /// </summary>
    [DbContext(typeof(ApplicationDBContext))]
    [Migration("20261125120000_AddNewsletterTokens")]
    public partial class AddNewsletterTokens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ConfirmationToken",
                table: "NewsletterSubscribers",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConfirmationTokenExpiresAt",
                table: "NewsletterSubscribers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnsubscribeToken",
                table: "NewsletterSubscribers",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewsletterSubscribers_ConfirmationToken",
                table: "NewsletterSubscribers",
                column: "ConfirmationToken");

            migrationBuilder.CreateIndex(
                name: "IX_NewsletterSubscribers_UnsubscribeToken",
                table: "NewsletterSubscribers",
                column: "UnsubscribeToken");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NewsletterSubscribers_ConfirmationToken",
                table: "NewsletterSubscribers");

            migrationBuilder.DropIndex(
                name: "IX_NewsletterSubscribers_UnsubscribeToken",
                table: "NewsletterSubscribers");

            migrationBuilder.DropColumn(
                name: "ConfirmationToken",
                table: "NewsletterSubscribers");

            migrationBuilder.DropColumn(
                name: "ConfirmationTokenExpiresAt",
                table: "NewsletterSubscribers");

            migrationBuilder.DropColumn(
                name: "UnsubscribeToken",
                table: "NewsletterSubscribers");
        }
    }
}
