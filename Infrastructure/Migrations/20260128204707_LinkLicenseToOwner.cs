using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class LinkLicenseToOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "License",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_License_OwnerId",
                table: "License",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_License_AspNetUsers_OwnerId",
                table: "License",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_License_AspNetUsers_OwnerId",
                table: "License");

            migrationBuilder.DropIndex(
                name: "IX_License_OwnerId",
                table: "License");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "License");
        }
    }
}
