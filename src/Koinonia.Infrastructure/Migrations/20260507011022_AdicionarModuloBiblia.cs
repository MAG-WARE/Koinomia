using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Koinonia.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarModuloBiblia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Anotacoes",
                columns: table => new
                {
                    AnotacaoID = table.Column<Guid>(type: "uuid", nullable: false),
                    AutorID = table.Column<int>(type: "integer", nullable: false),
                    GrupoID = table.Column<Guid>(type: "uuid", nullable: true),
                    LivroId = table.Column<int>(type: "integer", nullable: false),
                    Capitulo = table.Column<int>(type: "integer", nullable: false),
                    Versiculo = table.Column<int>(type: "integer", nullable: false),
                    Texto = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    VersiculoTexto = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Publica = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DataCriacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    DataAtualizacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Anotacoes", x => x.AnotacaoID);
                    table.ForeignKey(
                        name: "FK_Anotacoes_Grupos_GrupoID",
                        column: x => x.GrupoID,
                        principalTable: "Grupos",
                        principalColumn: "GrupoID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Anotacoes_Pessoas_AutorID",
                        column: x => x.AutorID,
                        principalTable: "Pessoas",
                        principalColumn: "PessoaID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AnotacaoReacoes",
                columns: table => new
                {
                    AnotacaoReacaoID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AnotacaoID = table.Column<Guid>(type: "uuid", nullable: false),
                    PessoaID = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnotacaoReacoes", x => x.AnotacaoReacaoID);
                    table.ForeignKey(
                        name: "FK_AnotacaoReacoes_Anotacoes_AnotacaoID",
                        column: x => x.AnotacaoID,
                        principalTable: "Anotacoes",
                        principalColumn: "AnotacaoID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AnotacaoReacoes_Pessoas_PessoaID",
                        column: x => x.PessoaID,
                        principalTable: "Pessoas",
                        principalColumn: "PessoaID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnotacaoReacoes_AnotacaoID_PessoaID_Tipo",
                table: "AnotacaoReacoes",
                columns: new[] { "AnotacaoID", "PessoaID", "Tipo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnotacaoReacoes_PessoaID",
                table: "AnotacaoReacoes",
                column: "PessoaID");

            migrationBuilder.CreateIndex(
                name: "IX_Anotacoes_AutorID",
                table: "Anotacoes",
                column: "AutorID");

            migrationBuilder.CreateIndex(
                name: "IX_Anotacoes_GrupoID",
                table: "Anotacoes",
                column: "GrupoID");

            migrationBuilder.CreateIndex(
                name: "IX_Anotacoes_LivroId_Capitulo_Versiculo",
                table: "Anotacoes",
                columns: new[] { "LivroId", "Capitulo", "Versiculo" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnotacaoReacoes");

            migrationBuilder.DropTable(
                name: "Anotacoes");
        }
    }
}
