using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Donaciones_Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Estados",
                columns: table => new
                {
                    EstadoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Estados__FEF86B604EBDEACD", x => x.EstadoID);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RolID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Roles__F92302D16F575AB4", x => x.RolID);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    UsuarioID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Contrasena = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Apellido = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Telefono = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    ImagenUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Usuarios__2B3DE798BE65A41C", x => x.UsuarioID);
                });

            migrationBuilder.CreateTable(
                name: "Campanias",
                columns: table => new
                {
                    CampaniaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    FechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaFin = table.Column<DateOnly>(type: "date", nullable: true),
                    MetaRecaudacion = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    MontoRecaudado = table.Column<decimal>(type: "decimal(12,2)", nullable: true, defaultValue: 0m),
                    UsuarioIDCreador = table.Column<int>(type: "int", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    ImagenUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Campania__C3E650CC1D0D60FB", x => x.CampaniaID);
                    table.ForeignKey(
                        name: "FK__Campanias__Usuar__46E78A0C",
                        column: x => x.UsuarioIDCreador,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioID");
                });

            migrationBuilder.CreateTable(
                name: "Mensajes",
                columns: table => new
                {
                    MensajeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioOrigen = table.Column<int>(type: "int", nullable: false),
                    UsuarioDestino = table.Column<int>(type: "int", nullable: true),
                    Asunto = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Contenido = table.Column<string>(type: "text", nullable: false),
                    FechaEnvio = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Leido = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    Respondido = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Mensajes__FEA0557F266CB905", x => x.MensajeID);
                    table.ForeignKey(
                        name: "FK__Mensajes__Usuari__5FB337D6",
                        column: x => x.UsuarioOrigen,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioID");
                    table.ForeignKey(
                        name: "FK__Mensajes__Usuari__60A75C0F",
                        column: x => x.UsuarioDestino,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioID");
                });

            migrationBuilder.CreateTable(
                name: "UsuariosRoles",
                columns: table => new
                {
                    UsuarioRolID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioID = table.Column<int>(type: "int", nullable: false),
                    RolID = table.Column<int>(type: "int", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Usuarios__C869CD2AE73F723D", x => x.UsuarioRolID);
                    table.ForeignKey(
                        name: "FK__UsuariosR__RolID__412EB0B6",
                        column: x => x.RolID,
                        principalTable: "Roles",
                        principalColumn: "RolID");
                    table.ForeignKey(
                        name: "FK__UsuariosR__Usuar__403A8C7D",
                        column: x => x.UsuarioID,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioID");
                });

            migrationBuilder.CreateTable(
                name: "Asignaciones",
                columns: table => new
                {
                    AsignacionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CampaniaID = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    ImagenUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuarioID = table.Column<int>(type: "int", nullable: false),
                    Comprobante = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Asignaci__D82B5BB7E2742626", x => x.AsignacionID);
                    table.ForeignKey(
                        name: "FK__Asignacio__Campa__5629CD9C",
                        column: x => x.CampaniaID,
                        principalTable: "Campanias",
                        principalColumn: "CampaniaID");
                    table.ForeignKey(
                        name: "FK__Asignacio__Usuar__571DF1D5",
                        column: x => x.UsuarioID,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioID");
                });

            migrationBuilder.CreateTable(
                name: "Donaciones",
                columns: table => new
                {
                    DonacionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioID = table.Column<int>(type: "int", nullable: true),
                    CampaniaID = table.Column<int>(type: "int", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    TipoDonacion = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    FechaDonacion = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    EstadoID = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    EsAnonima = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Donacion__9F5DEEE7866601E3", x => x.DonacionID);
                    table.ForeignKey(
                        name: "FK__Donacione__Campa__5165187F",
                        column: x => x.CampaniaID,
                        principalTable: "Campanias",
                        principalColumn: "CampaniaID");
                    table.ForeignKey(
                        name: "FK__Donacione__Estad__52593CB8",
                        column: x => x.EstadoID,
                        principalTable: "Estados",
                        principalColumn: "EstadoID");
                    table.ForeignKey(
                        name: "FK__Donacione__Usuar__5070F446",
                        column: x => x.UsuarioID,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioID");
                });

            migrationBuilder.CreateTable(
                name: "RespuestasMensajes",
                columns: table => new
                {
                    RespuestaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MensajeID = table.Column<int>(type: "int", nullable: false),
                    UsuarioID = table.Column<int>(type: "int", nullable: false),
                    Contenido = table.Column<string>(type: "text", nullable: false),
                    FechaRespuesta = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Respuest__31F7FC3132B8C8E3", x => x.RespuestaID);
                    table.ForeignKey(
                        name: "FK__Respuesta__Mensa__6477ECF3",
                        column: x => x.MensajeID,
                        principalTable: "Mensajes",
                        principalColumn: "MensajeID");
                    table.ForeignKey(
                        name: "FK__Respuesta__Usuar__656C112C",
                        column: x => x.UsuarioID,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioID");
                });

            migrationBuilder.CreateTable(
                name: "DetallesAsignacion",
                columns: table => new
                {
                    DetalleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AsignacionID = table.Column<int>(type: "int", nullable: false),
                    Concepto = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    ImagenUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Detalles__6E19D6FA2E82FF33", x => x.DetalleID);
                    table.ForeignKey(
                        name: "FK__DetallesA__Asign__59FA5E80",
                        column: x => x.AsignacionID,
                        principalTable: "Asignaciones",
                        principalColumn: "AsignacionID");
                });

            migrationBuilder.CreateTable(
                name: "DonacionesAsignaciones",
                columns: table => new
                {
                    DonacionAsignacionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonacionID = table.Column<int>(type: "int", nullable: false),
                    AsignacionID = table.Column<int>(type: "int", nullable: false),
                    MontoAsignado = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    FechaAsignacion = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Donacion__41E19328FCDA2AB3", x => x.DonacionAsignacionID);
                    table.ForeignKey(
                        name: "FK__Donacione__Asign__6A30C649",
                        column: x => x.AsignacionID,
                        principalTable: "Asignaciones",
                        principalColumn: "AsignacionID");
                    table.ForeignKey(
                        name: "FK__Donacione__Donac__693CA210",
                        column: x => x.DonacionID,
                        principalTable: "Donaciones",
                        principalColumn: "DonacionID");
                });

            migrationBuilder.CreateTable(
                name: "SaldosDonaciones",
                columns: table => new
                {
                    SaldoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonacionID = table.Column<int>(type: "int", nullable: false),
                    MontoOriginal = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    MontoUtilizado = table.Column<decimal>(type: "decimal(12,2)", nullable: true, defaultValue: 0m),
                    SaldoDisponible = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    UltimaActualizacion = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__SaldosDo__FF916F49EE6F1818", x => x.SaldoID);
                    table.ForeignKey(
                        name: "FK__SaldosDon__Donac__6FE99F9F",
                        column: x => x.DonacionID,
                        principalTable: "Donaciones",
                        principalColumn: "DonacionID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_CampaniaID",
                table: "Asignaciones",
                column: "CampaniaID");

            migrationBuilder.CreateIndex(
                name: "IX_Asignaciones_UsuarioID",
                table: "Asignaciones",
                column: "UsuarioID");

            migrationBuilder.CreateIndex(
                name: "IX_Campanias_UsuarioIDCreador",
                table: "Campanias",
                column: "UsuarioIDCreador");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesAsignacion_AsignacionID",
                table: "DetallesAsignacion",
                column: "AsignacionID");

            migrationBuilder.CreateIndex(
                name: "IX_Donaciones_CampaniaID",
                table: "Donaciones",
                column: "CampaniaID");

            migrationBuilder.CreateIndex(
                name: "IX_Donaciones_EstadoID",
                table: "Donaciones",
                column: "EstadoID");

            migrationBuilder.CreateIndex(
                name: "IX_Donaciones_UsuarioID",
                table: "Donaciones",
                column: "UsuarioID");

            migrationBuilder.CreateIndex(
                name: "IX_DonacionesAsignaciones_AsignacionID",
                table: "DonacionesAsignaciones",
                column: "AsignacionID");

            migrationBuilder.CreateIndex(
                name: "IX_DonacionesAsignaciones_DonacionID",
                table: "DonacionesAsignaciones",
                column: "DonacionID");

            migrationBuilder.CreateIndex(
                name: "IX_Mensajes_UsuarioDestino",
                table: "Mensajes",
                column: "UsuarioDestino");

            migrationBuilder.CreateIndex(
                name: "IX_Mensajes_UsuarioOrigen",
                table: "Mensajes",
                column: "UsuarioOrigen");

            migrationBuilder.CreateIndex(
                name: "IX_RespuestasMensajes_MensajeID",
                table: "RespuestasMensajes",
                column: "MensajeID");

            migrationBuilder.CreateIndex(
                name: "IX_RespuestasMensajes_UsuarioID",
                table: "RespuestasMensajes",
                column: "UsuarioID");

            migrationBuilder.CreateIndex(
                name: "UQ__Roles__75E3EFCF353764BD",
                table: "Roles",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__SaldosDo__9F5DEEE6B02EE948",
                table: "SaldosDonaciones",
                column: "DonacionID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Usuarios__A9D10534BDD6BBBA",
                table: "Usuarios",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosRoles_RolID",
                table: "UsuariosRoles",
                column: "RolID");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosRoles_UsuarioID",
                table: "UsuariosRoles",
                column: "UsuarioID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetallesAsignacion");

            migrationBuilder.DropTable(
                name: "DonacionesAsignaciones");

            migrationBuilder.DropTable(
                name: "RespuestasMensajes");

            migrationBuilder.DropTable(
                name: "SaldosDonaciones");

            migrationBuilder.DropTable(
                name: "UsuariosRoles");

            migrationBuilder.DropTable(
                name: "Asignaciones");

            migrationBuilder.DropTable(
                name: "Mensajes");

            migrationBuilder.DropTable(
                name: "Donaciones");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Campanias");

            migrationBuilder.DropTable(
                name: "Estados");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
