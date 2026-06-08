using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace U2_ProyectoBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddMusicaCampos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Album",
                table: "Contenidos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Artista",
                table: "Contenidos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 1,
                columns: new[] { "Album", "Artista" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 2,
                columns: new[] { "Album", "Artista" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 3,
                columns: new[] { "Album", "Artista" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 4,
                columns: new[] { "Album", "Artista" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 5,
                columns: new[] { "Album", "Artista" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 6,
                columns: new[] { "Album", "Artista" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Contenidos",
                keyColumn: "IdContenido",
                keyValue: 7,
                columns: new[] { "Album", "Artista" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 23, 28, 286, DateTimeKind.Local).AddTicks(5796));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 2,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 23, 28, 286, DateTimeKind.Local).AddTicks(5798));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 3,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 23, 28, 286, DateTimeKind.Local).AddTicks(5800));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 4,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 23, 28, 286, DateTimeKind.Local).AddTicks(5801));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 5,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 23, 28, 286, DateTimeKind.Local).AddTicks(5803));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Album",
                table: "Contenidos");

            migrationBuilder.DropColumn(
                name: "Artista",
                table: "Contenidos");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 13, 26, 862, DateTimeKind.Local).AddTicks(1988));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 2,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 13, 26, 862, DateTimeKind.Local).AddTicks(1991));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 3,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 13, 26, 862, DateTimeKind.Local).AddTicks(1992));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 4,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 13, 26, 862, DateTimeKind.Local).AddTicks(1993));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 5,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 15, 13, 26, 862, DateTimeKind.Local).AddTicks(1995));
        }
    }
}
