using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ZadaniePR.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BedTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(300)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BedTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Pesel = table.Column<string>(type: "char(11)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Sex = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Pesel);
                });

            migrationBuilder.CreateTable(
                name: "Wards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(300)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Admissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdmissionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DischargeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PatientPesel = table.Column<string>(type: "char(11)", nullable: false),
                    WardId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Admissions_Patients_PatientPesel",
                        column: x => x.PatientPesel,
                        principalTable: "Patients",
                        principalColumn: "Pesel",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Admissions_Wards_WardId",
                        column: x => x.WardId,
                        principalTable: "Wards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(4)", nullable: false),
                    WardId = table.Column<int>(type: "int", nullable: false),
                    HasTv = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_Wards_WardId",
                        column: x => x.WardId,
                        principalTable: "Wards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Beds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<string>(type: "varchar(4)", nullable: false),
                    BedTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Beds_BedTypes_BedTypeId",
                        column: x => x.BedTypeId,
                        principalTable: "BedTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Beds_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BedAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientPesel = table.Column<string>(type: "char(11)", nullable: false),
                    BedId = table.Column<int>(type: "int", nullable: false),
                    From = table.Column<DateTime>(type: "datetime2", nullable: false),
                    To = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BedAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BedAssignments_Beds_BedId",
                        column: x => x.BedId,
                        principalTable: "Beds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BedAssignments_Patients_PatientPesel",
                        column: x => x.PatientPesel,
                        principalTable: "Patients",
                        principalColumn: "Pesel",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "BedTypes",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Łóżko standardowe", "Standard" },
                    { 2, "Łóżko OIOM", "Intensywna terapia" },
                    { 3, "Łóżko rehabilitacyjne", "Rehabilitacyjne" },
                    { 4, "Łóżko pediatryczne", "Dziecięce" },
                    { 5, "Łóżko sterowane elektrycznie", "Elektryczne" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Pesel", "Age", "FirstName", "LastName", "Sex" },
                values: new object[,]
                {
                    { "04122098765", 20, "Zuzanna", "Kaczmarek", false },
                    { "68111122233", 57, "Marek", "Lewandowski", true },
                    { "72031245678", 53, "Piotr", "Wiśniewski", true },
                    { "85050567890", 40, "Anna", "Nowak", false },
                    { "90010112345", 35, "Jan", "Kowalski", true }
                });

            migrationBuilder.InsertData(
                table: "Wards",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Oddział chorób serca i układu krążenia", "Kardiologia" },
                    { 2, "Oddział chirurgii ogólnej", "Chirurgia" },
                    { 3, "Oddział leczenia urazów i schorzeń kości", "Ortopedia" },
                    { 4, "Oddział dziecięcy", "Pediatria" },
                    { 5, "Oddział chorób układu nerwowego", "Neurologia" }
                });

            migrationBuilder.InsertData(
                table: "Admissions",
                columns: new[] { "Id", "AdmissionDate", "DischargeDate", "PatientPesel", "WardId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 5, 14, 0, 0, 0, DateTimeKind.Unspecified), "90010112345", 1 },
                    { 2, new DateTime(2026, 5, 3, 9, 30, 0, 0, DateTimeKind.Unspecified), null, "85050567890", 2 },
                    { 3, new DateTime(2026, 5, 6, 12, 15, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 10, 11, 0, 0, 0, DateTimeKind.Unspecified), "72031245678", 3 },
                    { 4, new DateTime(2026, 5, 8, 8, 45, 0, 0, DateTimeKind.Unspecified), null, "04122098765", 4 },
                    { 5, new DateTime(2026, 5, 9, 16, 20, 0, 0, DateTimeKind.Unspecified), null, "68111122233", 5 }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "HasTv", "WardId" },
                values: new object[,]
                {
                    { "A101", true, 1 },
                    { "B201", true, 2 },
                    { "C301", false, 3 },
                    { "D401", true, 4 },
                    { "E501", false, 5 }
                });

            migrationBuilder.InsertData(
                table: "Beds",
                columns: new[] { "Id", "BedTypeId", "RoomId" },
                values: new object[,]
                {
                    { 1, 1, "A101" },
                    { 2, 2, "B201" },
                    { 3, 3, "C301" },
                    { 4, 4, "D401" },
                    { 5, 5, "E501" }
                });

            migrationBuilder.InsertData(
                table: "BedAssignments",
                columns: new[] { "Id", "BedId", "From", "PatientPesel", "To" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 5, 1, 10, 30, 0, 0, DateTimeKind.Unspecified), "90010112345", new DateTime(2026, 5, 5, 13, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 2, new DateTime(2026, 5, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), "85050567890", null },
                    { 3, 3, new DateTime(2026, 5, 6, 12, 30, 0, 0, DateTimeKind.Unspecified), "72031245678", new DateTime(2026, 5, 10, 10, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 4, new DateTime(2026, 5, 8, 9, 0, 0, 0, DateTimeKind.Unspecified), "04122098765", null },
                    { 5, 5, new DateTime(2026, 5, 9, 17, 0, 0, 0, DateTimeKind.Unspecified), "68111122233", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Admissions_PatientPesel",
                table: "Admissions",
                column: "PatientPesel");

            migrationBuilder.CreateIndex(
                name: "IX_Admissions_WardId",
                table: "Admissions",
                column: "WardId");

            migrationBuilder.CreateIndex(
                name: "IX_BedAssignments_BedId",
                table: "BedAssignments",
                column: "BedId");

            migrationBuilder.CreateIndex(
                name: "IX_BedAssignments_PatientPesel",
                table: "BedAssignments",
                column: "PatientPesel");

            migrationBuilder.CreateIndex(
                name: "IX_Beds_BedTypeId",
                table: "Beds",
                column: "BedTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Beds_RoomId",
                table: "Beds",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_WardId",
                table: "Rooms",
                column: "WardId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admissions");

            migrationBuilder.DropTable(
                name: "BedAssignments");

            migrationBuilder.DropTable(
                name: "Beds");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "BedTypes");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Wards");
        }
    }
}
