using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChattApplication.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddChatFlagsColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAt",
                table: "ChatMembers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsArchived",
                table: "ChatMembers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFavorite",
                table: "ChatMembers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMuted",
                table: "ChatMembers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPinned",
                table: "ChatMembers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PinnedAt",
                table: "ChatMembers",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArchivedAt",
                table: "ChatMembers");

            migrationBuilder.DropColumn(
                name: "IsArchived",
                table: "ChatMembers");

            migrationBuilder.DropColumn(
                name: "IsFavorite",
                table: "ChatMembers");

            migrationBuilder.DropColumn(
                name: "IsMuted",
                table: "ChatMembers");

            migrationBuilder.DropColumn(
                name: "IsPinned",
                table: "ChatMembers");

            migrationBuilder.DropColumn(
                name: "PinnedAt",
                table: "ChatMembers");
        }
    }
}
