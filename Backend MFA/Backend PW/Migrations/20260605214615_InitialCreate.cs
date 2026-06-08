using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace U2_ProyectoBackend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Calificaciones",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdContenido = table.Column<int>(type: "int", nullable: false),
                    Puntuacion = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: false),
                    FechaCalificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Calificaciones", x => new { x.IdUsuario, x.IdContenido });
                    table.CheckConstraint("CK_Puntuacion", "Puntuacion >= 1 AND Puntuacion <= 5");
                });

            migrationBuilder.CreateTable(
                name: "Favoritos",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdContenido = table.Column<int>(type: "int", nullable: false),
                    FechaAgregado = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favoritos", x => new { x.IdUsuario, x.IdContenido });
                });

            migrationBuilder.CreateTable(
                name: "Generos",
                columns: table => new
                {
                    IdGenero = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Generos", x => x.IdGenero);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Contrasena = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.IdUsuario);
                });

            migrationBuilder.CreateTable(
                name: "Contenidos",
                columns: table => new
                {
                    IdContenido = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TipoContenido = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaLanzamiento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdGenero = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contenidos", x => x.IdContenido);
                    table.ForeignKey(
                        name: "FK_Contenidos_Generos_IdGenero",
                        column: x => x.IdGenero,
                        principalTable: "Generos",
                        principalColumn: "IdGenero",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Generos",
                columns: new[] { "IdGenero", "Nombre" },
                values: new object[,]
                {
                    { 1, "Accion" },
                    { 2, "Comedia" },
                    { 3, "Drama" },
                    { 4, "Ciencia Ficcion" },
                    { 5, "Terror" },
                    { 6, "Romance" },
                    { 7, "Documental" },
                    { 8, "Animacion" },
                    { 9, "Rock" },
                    { 10, "Pop" },
                    { 11, "Hip Hop" },
                    { 12, "Electronica" },
                    { 13, "Jazz" },
                    { 14, "Clasica" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "IdUsuario", "Contrasena", "Correo", "FechaRegistro", "Nombre" },
                values: new object[,]
                {
                    { 1, "123456", "ana.sofia@email.com", new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9814), "Ana Sofia Lopez" },
                    { 2, "123456", "cmendoza@email.com", new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9815), "Carlos Mendoza" },
                    { 3, "123456", "lucia.fer@email.com", new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9817), "Lucia Fernandez" },
                    { 4, "123456", "roberto.s@email.com", new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9818), "Roberto Sanchez" },
                    { 5, "123456", "val.torres@email.com", new DateTime(2026, 6, 5, 14, 46, 15, 751, DateTimeKind.Local).AddTicks(9819), "Valeria Torres" }
                });

            migrationBuilder.InsertData(
                table: "Contenidos",
                columns: new[] { "IdContenido", "FechaLanzamiento", "IdGenero", "TipoContenido", "Titulo" },
                values: new object[,]
                {
                    { 1, new DateTime(2015, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Pelicula", "Mad Max: Furia en el camino" },
                    { 2, new DateTime(1988, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Pelicula", "Duro de Matar" },
                    { 3, new DateTime(2007, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Pelicula", "Supercool" },
                    { 4, new DateTime(1972, 3, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Pelicula", "El Padrino" },
                    { 5, new DateTime(1999, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Pelicula", "Matrix" },
                    { 6, new DateTime(2014, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Pelicula", "Interestelar" },
                    { 7, new DateTime(2005, 3, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Serie", "The Office" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contenidos_IdGenero",
                table: "Contenidos",
                column: "IdGenero");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Calificaciones");

            migrationBuilder.DropTable(
                name: "Contenidos");

            migrationBuilder.DropTable(
                name: "Favoritos");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Generos");
        }
    }
}
