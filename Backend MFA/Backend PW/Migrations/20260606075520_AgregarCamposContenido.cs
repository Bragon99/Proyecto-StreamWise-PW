using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace U2_ProyectoBackend.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCamposContenido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoverArt",
                table: "Contenidos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "Contenidos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 1,
                columns: new[] { "CoverArt", "Descripcion" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 2,
                columns: new[] { "CoverArt", "Descripcion" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 3,
                columns: new[] { "CoverArt", "Descripcion" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 4,
                columns: new[] { "CoverArt", "Descripcion" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 5,
                columns: new[] { "CoverArt", "Descripcion" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 6,
                columns: new[] { "CoverArt", "Descripcion" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 7,
                columns: new[] { "CoverArt", "Descripcion" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 6, 0, 55, 20, 2, DateTimeKind.Local).AddTicks(4950));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 2,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 6, 0, 55, 20, 2, DateTimeKind.Local).AddTicks(4956));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 3,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 6, 0, 55, 20, 2, DateTimeKind.Local).AddTicks(4961));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 4,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 6, 0, 55, 20, 2, DateTimeKind.Local).AddTicks(4966));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 5,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 6, 0, 55, 20, 2, DateTimeKind.Local).AddTicks(4969));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverArt",
                table: "Contenidos");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "Contenidos");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8904));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 2,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8906));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 3,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8907));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 4,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8909));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 5,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 39, 19, 493, DateTimeKind.Local).AddTicks(8910));
        }
    }
}
