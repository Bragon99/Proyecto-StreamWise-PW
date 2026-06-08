using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace U2_ProyectoBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddRolToUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Rol",
                table: "Usuarios",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1,
                columns: new[] { "FechaRegistro", "Rol" },
                values: new object[] { new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8904), "Usuario" });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 2,
                columns: new[] { "FechaRegistro", "Rol" },
                values: new object[] { new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8906), "Usuario" });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 3,
                columns: new[] { "FechaRegistro", "Rol" },
                values: new object[] { new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8907), "Usuario" });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 4,
                columns: new[] { "FechaRegistro", "Rol" },
                values: new object[] { new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8909), "Usuario" });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 5,
                columns: new[] { "FechaRegistro", "Rol" },
                values: new object[] { new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8910), "Usuario" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rol",
                table: "Usuarios");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 35, 36, 629, DateTimeKind.Local).AddTicks(7094));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 2,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 35, 36, 629, DateTimeKind.Local).AddTicks(7095));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 3,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 35, 36, 629, DateTimeKind.Local).AddTicks(7096));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 4,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 35, 36, 629, DateTimeKind.Local).AddTicks(7097));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 5,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 35, 36, 629, DateTimeKind.Local).AddTicks(7099));
        }
    }
}
