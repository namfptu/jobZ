using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobGenZZ.Migrations
{
    /// <inheritdoc />
    public partial class PremiumLogic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PremiumExpiryDate",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PremiumPackageId",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProfileViews",
                table: "StudentProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsPremiumJob",
                table: "JobPosts",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PremiumExpiryDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PremiumPackageId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ProfileViews",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "IsPremiumJob",
                table: "JobPosts");
        }
    }
}
