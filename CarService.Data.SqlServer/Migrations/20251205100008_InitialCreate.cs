using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarService.Data.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AutoMechanics",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AutoMechanicFirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AutoMechanicLastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AutoMechanicPatronymic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AutoMechanicNumberPhone = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutoMechanics", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "RepairApplications",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientFirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientLastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClientPatronymic = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionOfTheProblem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CarModel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusApplication = table.Column<int>(type: "int", nullable: false),
                    AutoMechanicID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairApplications", x => x.ID);
                    table.ForeignKey(
                        name: "FK_RepairApplications_AutoMechanics_AutoMechanicID",
                        column: x => x.AutoMechanicID,
                        principalTable: "AutoMechanics",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RepairApplications_AutoMechanicID",
                table: "RepairApplications",
                column: "AutoMechanicID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RepairApplications");

            migrationBuilder.DropTable(
                name: "AutoMechanics");
        }
    }
}
