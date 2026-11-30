using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinica_Agora_Vai.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClinicaDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Consulta",
                columns: table => new
                {
                    consulta_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    consulta_paciente_ID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    consulta__medico_ID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    consulta_data_hora = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consulta", x => x.consulta_ID);
                });

            migrationBuilder.CreateTable(
                name: "Medico",
                columns: table => new
                {
                    medico_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    medico_nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    medico_CRM = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    medico_especialidade = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medico", x => x.medico_ID);
                });

            migrationBuilder.CreateTable(
                name: "Paciente",
                columns: table => new
                {
                    paciente_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    paciente_nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    paciente_CPF = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    paciente_telefone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    paciente_nascimento = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paciente", x => x.paciente_ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consulta");

            migrationBuilder.DropTable(
                name: "Medico");

            migrationBuilder.DropTable(
                name: "Paciente");
        }
    }
}
