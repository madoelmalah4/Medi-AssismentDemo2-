using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MediCare_System.Migrations
{
    /// <inheritdoc />
    public partial class InitialMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HeadOfDepartment = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Specialization = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExperienceYears = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doctors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_doctors_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "invoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TotalAmount = table.Column<int>(type: "int", nullable: false),
                    DateIssued = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_invoices_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_appointments_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_appointments_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "departments",
                columns: new[] { "Id", "HeadOfDepartment", "Name" },
                values: new object[,]
                {
                    { 1, "Abdo", "MidDep" },
                    { 2, "Mado", "MadoDep" },
                    { 3, "Elzengy", "ElzengyDep" }
                });

            migrationBuilder.InsertData(
                table: "patients",
                columns: new[] { "Id", "DateOfBirth", "Email", "FullName", "Phone" },
                values: new object[,]
                {
                    { 1, new DateTime(2007, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sobhy@gmail.com", "Sobhy Mohammed", "01010952434" },
                    { 2, new DateTime(2007, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gamal@gmail.com", "Gamal Yahia", "01111543545" },
                    { 3, new DateTime(2007, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Elzol@gmail.com", "Elzol Ahmed", "01252935749" }
                });

            migrationBuilder.InsertData(
                table: "doctors",
                columns: new[] { "Id", "DepartmentId", "ExperienceYears", "Name", "Specialization" },
                values: new object[,]
                {
                    { 1, 1, 20, "Dr . Mohammed", "Bone Doc" },
                    { 2, 1, 10, "Dr . Ahmed", "Women Doc" },
                    { 3, 2, 5, "Dr . Sharnoby", "Brain Doc" },
                    { 4, 2, 30, "Dr . Karkar", "Ass Doc" }
                });

            migrationBuilder.InsertData(
                table: "invoices",
                columns: new[] { "Id", "DateIssued", "PatientId", "TotalAmount" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 300 },
                    { 2, new DateTime(2025, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1000 }
                });

            migrationBuilder.InsertData(
                table: "appointments",
                columns: new[] { "Id", "Date", "DoctorId", "Fee", "PatientId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 100m, 1, "Completed" },
                    { 2, new DateTime(2025, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 400m, 2, "Cancelled" },
                    { 3, new DateTime(2025, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 1000m, 3, "Completed" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_appointments_DoctorId",
                table: "appointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_appointments_PatientId",
                table: "appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_departments_Name",
                table: "departments",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_doctors_DepartmentId",
                table: "doctors",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_doctors_Name",
                table: "doctors",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_invoices_PatientId",
                table: "invoices",
                column: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "appointments");

            migrationBuilder.DropTable(
                name: "invoices");

            migrationBuilder.DropTable(
                name: "doctors");

            migrationBuilder.DropTable(
                name: "patients");

            migrationBuilder.DropTable(
                name: "departments");
        }
    }
}
