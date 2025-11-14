using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DesafioApi.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Racas",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Raca_Id = table.Column<string>(nullable: true),
                    Especie = table.Column<string>(nullable: true),
                    Nome = table.Column<string>(nullable: true),
                    Expectativa_De_Vida = table.Column<string>(nullable: true),
                    Temperamento = table.Column<string>(nullable: true),
                    Origem = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Racas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pets",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RacaId = table.Column<int>(nullable: false),
                    Nome = table.Column<string>(nullable: true),
                    Especie = table.Column<string>(nullable: true),
                    Tutor = table.Column<string>(nullable: true),
                    EmailTutor = table.Column<string>(nullable: true),
                    RacaNome = table.Column<string>(nullable: true),
                    Idade = table.Column<decimal>(nullable: false),
                    Peso = table.Column<decimal>(nullable: false),
                    Cor = table.Column<string>(nullable: true),
                    Descricao = table.Column<string>(nullable: true),
                    ImageUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pets_Racas_RacaId",
                        column: x => x.RacaId,
                        principalTable: "Racas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pets_RacaId",
                table: "Pets",
                column: "RacaId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pets");

            migrationBuilder.DropTable(
                name: "Racas");
        }
    }
}
