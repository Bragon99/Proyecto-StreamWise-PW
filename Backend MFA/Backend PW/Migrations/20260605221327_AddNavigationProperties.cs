using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace U2_ProyectoBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddNavigationProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.CreateIndex(
                name: "IX_Favoritos_IdContenido",
                table: "Favoritos",
                column: "IdContenido");

            migrationBuilder.CreateIndex(
                name: "IX_Calificaciones_IdContenido",
                table: "Calificaciones",
                column: "IdContenido");

            migrationBuilder.AddForeignKey(
                name: "FK_Calificaciones_Contenidos_IdContenido",
                table: "Calificaciones",
                column: "IdContenido",
                principalTable: "Contenidos",
                principalColumn: "IdContenido",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Favoritos_Contenidos_IdContenido",
                table: "Favoritos",
                column: "IdContenido",
                principalTable: "Contenidos",
                principalColumn: "IdContenido",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calificaciones_Contenidos_IdContenido",
                table: "Calificaciones");

            migrationBuilder.DropForeignKey(
                name: "FK_Favoritos_Contenidos_IdContenido",
                table: "Favoritos");

            migrationBuilder.DropIndex(
                name: "IX_Favoritos_IdContenido",
                table: "Favoritos");

            migrationBuilder.DropIndex(
                name: "IX_Calificaciones_IdContenido",
                table: "Calificaciones");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 1,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9814));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 2,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9815));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 3,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9817));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 4,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9818));

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "IdUsuario",
                keyValue: 5,
                column: "FechaRegistro",
                value: new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9819));
        }
    }
}
