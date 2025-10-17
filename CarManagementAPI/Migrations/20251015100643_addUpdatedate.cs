using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class addUpdatedate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "Cars",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "Brands",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "Cars");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "Brands");
        }
    }
}
