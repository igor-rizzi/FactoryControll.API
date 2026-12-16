using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FactoryControll.InfraData.Migrations
{
    /// <inheritdoc />
    public partial class PadronizacaoDoModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Colaboradores_Cargos_CargoId1",
                table: "Colaboradores");

            migrationBuilder.DropForeignKey(
                name: "FK_Colaboradores_Funcoes_FuncaoId1",
                table: "Colaboradores");

            migrationBuilder.DropIndex(
                name: "IX_Colaboradores_CargoId1",
                table: "Colaboradores");

            migrationBuilder.DropIndex(
                name: "IX_Colaboradores_FuncaoId1",
                table: "Colaboradores");

            migrationBuilder.DropIndex(
                name: "IX_Colaboradores_UsuarioId",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "Senha",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "UserLoginId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "CargoId1",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "FuncaoId1",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Usuarios",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "TiposDespesa",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DataDespesa",
                table: "Reembolsos",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Reembolsos",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Funcoes",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Funcoes",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DataRescisao",
                table: "Colaboradores",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DataNascimento",
                table: "Colaboradores",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DataAdmissao",
                table: "Colaboradores",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Colaboradores",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Cargos",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Cargos",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "TiposDespesa");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Reembolsos");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Funcoes");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Colaboradores");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Cargos");

            migrationBuilder.AddColumn<string>(
                name: "Senha",
                table: "Usuarios",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserLoginId",
                table: "Usuarios",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataDespesa",
                table: "Reembolsos",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Funcoes",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataRescisao",
                table: "Colaboradores",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataNascimento",
                table: "Colaboradores",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataAdmissao",
                table: "Colaboradores",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<long>(
                name: "CargoId1",
                table: "Colaboradores",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FuncaoId1",
                table: "Colaboradores",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "UsuarioId",
                table: "Colaboradores",
                type: "bigint",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Descricao",
                table: "Cargos",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_CargoId1",
                table: "Colaboradores",
                column: "CargoId1");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_FuncaoId1",
                table: "Colaboradores",
                column: "FuncaoId1");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_UsuarioId",
                table: "Colaboradores",
                column: "UsuarioId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Colaboradores_Cargos_CargoId1",
                table: "Colaboradores",
                column: "CargoId1",
                principalTable: "Cargos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Colaboradores_Funcoes_FuncaoId1",
                table: "Colaboradores",
                column: "FuncaoId1",
                principalTable: "Funcoes",
                principalColumn: "Id");
        }
    }
}
