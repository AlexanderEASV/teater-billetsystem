using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Teater.Api.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Medarbejdere",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Brugernavn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rolle = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medarbejdere", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sale",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Navn = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sale", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Forestillinger",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalId = table.Column<int>(type: "int", nullable: false),
                    Titel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Beskrivelse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrisA = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrisB = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrisC = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SalgAabent = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Forestillinger", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Forestillinger_Sale_SalId",
                        column: x => x.SalId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pladser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalId = table.Column<int>(type: "int", nullable: false),
                    Omraade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Raekke = table.Column<int>(type: "int", nullable: false),
                    Nummer = table.Column<int>(type: "int", nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pladser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pladser_Sale_SalId",
                        column: x => x.SalId,
                        principalTable: "Sale",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Opforelser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ForestillingId = table.Column<int>(type: "int", nullable: false),
                    Tidspunkt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Opforelser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Opforelser_Forestillinger_ForestillingId",
                        column: x => x.ForestillingId,
                        principalTable: "Forestillinger",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bestillinger",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OpforelseId = table.Column<int>(type: "int", nullable: false),
                    Navn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bestillingsnummer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UdloeberKl = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bestillinger", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bestillinger_Opforelser_OpforelseId",
                        column: x => x.OpforelseId,
                        principalTable: "Opforelser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bestillingspladser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BestillingId = table.Column<int>(type: "int", nullable: false),
                    OpforelseId = table.Column<int>(type: "int", nullable: false),
                    PladsId = table.Column<int>(type: "int", nullable: false),
                    ErBarn = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bestillingspladser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bestillingspladser_Bestillinger_BestillingId",
                        column: x => x.BestillingId,
                        principalTable: "Bestillinger",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bestillingspladser_Opforelser_OpforelseId",
                        column: x => x.OpforelseId,
                        principalTable: "Opforelser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bestillingspladser_Pladser_PladsId",
                        column: x => x.PladsId,
                        principalTable: "Pladser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bestillinger_OpforelseId",
                table: "Bestillinger",
                column: "OpforelseId");

            migrationBuilder.CreateIndex(
                name: "IX_Bestillingspladser_BestillingId",
                table: "Bestillingspladser",
                column: "BestillingId");

            migrationBuilder.CreateIndex(
                name: "IX_Bestillingspladser_OpforelseId_PladsId",
                table: "Bestillingspladser",
                columns: new[] { "OpforelseId", "PladsId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bestillingspladser_PladsId",
                table: "Bestillingspladser",
                column: "PladsId");

            migrationBuilder.CreateIndex(
                name: "IX_Forestillinger_SalId",
                table: "Forestillinger",
                column: "SalId");

            migrationBuilder.CreateIndex(
                name: "IX_Opforelser_ForestillingId",
                table: "Opforelser",
                column: "ForestillingId");

            migrationBuilder.CreateIndex(
                name: "IX_Pladser_SalId",
                table: "Pladser",
                column: "SalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bestillingspladser");

            migrationBuilder.DropTable(
                name: "Medarbejdere");

            migrationBuilder.DropTable(
                name: "Bestillinger");

            migrationBuilder.DropTable(
                name: "Pladser");

            migrationBuilder.DropTable(
                name: "Opforelser");

            migrationBuilder.DropTable(
                name: "Forestillinger");

            migrationBuilder.DropTable(
                name: "Sale");
        }
    }
}
