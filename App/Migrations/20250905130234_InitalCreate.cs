using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace App.Migrations
{
    /// <inheritdoc />
    public partial class InitalCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "marque",
                columns: table => new
                {
                    idMarque = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nomMarque = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_marque", x => x.idMarque);
                });

            migrationBuilder.CreateTable(
                name: "typeProduit",
                columns: table => new
                {
                    idTypeProduit = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nomTypeProduit = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_typeProduit", x => x.idTypeProduit);
                });

            migrationBuilder.CreateTable(
                name: "produit",
                columns: table => new
                {
                    idProduit = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nomProduit = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    nomPhoto = table.Column<string>(type: "text", nullable: false),
                    uriPhoto = table.Column<string>(type: "text", nullable: false),
                    idTypeProduit = table.Column<int>(type: "integer", nullable: true),
                    idMarque = table.Column<int>(type: "integer", nullable: true),
                    stockReel = table.Column<int>(type: "integer", nullable: false),
                    stockMin = table.Column<int>(type: "integer", nullable: false),
                    stockMax = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_produit", x => x.idProduit);
                    table.ForeignKey(
                        name: "fk_produit_marque",
                        column: x => x.idMarque,
                        principalTable: "marque",
                        principalColumn: "idMarque",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_produits_type_produit",
                        column: x => x.idTypeProduit,
                        principalTable: "typeProduit",
                        principalColumn: "idTypeProduit",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_produit_idMarque",
                table: "produit",
                column: "idMarque");

            migrationBuilder.CreateIndex(
                name: "IX_produit_idTypeProduit",
                table: "produit",
                column: "idTypeProduit");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "produit");

            migrationBuilder.DropTable(
                name: "marque");

            migrationBuilder.DropTable(
                name: "typeProduit");
        }
    }
}
