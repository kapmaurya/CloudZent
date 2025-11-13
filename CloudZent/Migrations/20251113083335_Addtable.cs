using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CloudZent.Migrations
{
    /// <inheritdoc />
    public partial class Addtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Account" },
                    { 2, "HR" },
                    { 3, "Admin" },
                    { 4, "IT" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "DepartmentId", "HireDate", "Name", "Position" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alice Kumar", "Account Manager" },
                    { 2, 1, new DateTime(2024, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rahul Sharma", "Account Manager" },
                    { 3, 2, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Priya Verma", "HR Manager" },
                    { 4, 2, new DateTime(2022, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Suresh Patel", "Recruiter" },
                    { 5, 4, new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amit Singh", "Developer" },
                    { 6, 4, new DateTime(2023, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Neha Gupta", "Developer" },
                    { 7, 4, new DateTime(2023, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vikram Joshi", "System Admin" },
                    { 8, 1, new DateTime(2024, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sunita Rao", "Accountant" },
                    { 9, 3, new DateTime(2023, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rohit Mehra", "Admin Manager" },
                    { 10, 3, new DateTime(2017, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kavita Nair", "Admin" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DepartmentId",
                table: "Employees",
                column: "DepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
