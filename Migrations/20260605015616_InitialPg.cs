using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GuiasClinicasAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialPg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Icono = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "empresas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    NIT = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Direccion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Telefono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empresas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "guias_clinicas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Titulo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    EnlaceDocumento = table.Column<string>(type: "text", nullable: true),
                    NivelEvidencia = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FechaActualizacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_guias_clinicas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "hallazgos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hallazgos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Apellido = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Rol = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    UltimoAcceso = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_usuarios_empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "recomendaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GuiaId = table.Column<int>(type: "integer", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Texto = table.Column<string>(type: "text", nullable: false),
                    Justificacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recomendaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_recomendaciones_guias_clinicas_GuiaId",
                        column: x => x.GuiaId,
                        principalTable: "guias_clinicas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "algoritmos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    CategoriaId = table.Column<int>(type: "integer", nullable: false),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Icono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    EvidenciaRef = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_algoritmos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_algoritmos_categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "categorias",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_algoritmos_usuarios_CreadoPorId",
                        column: x => x.CreadoPorId,
                        principalTable: "usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "auditoria_cambios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TipoEntidad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EntidadId = table.Column<int>(type: "integer", nullable: false),
                    VersionId = table.Column<int>(type: "integer", nullable: true),
                    Accion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    FechaAccion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    DatosAntes = table.Column<string>(type: "text", nullable: true),
                    DatosDespues = table.Column<string>(type: "text", nullable: true),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auditoria_cambios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_auditoria_cambios_usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "casos_clinicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CategoriaId = table.Column<int>(type: "integer", nullable: false),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Enfoque = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Premisa = table.Column<string>(type: "text", nullable: false),
                    Pregunta = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ImagenDatos = table.Column<byte[]>(type: "bytea", nullable: true),
                    ImagenTipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Dificultad = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    GuiaClinicaId = table.Column<int>(type: "integer", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_casos_clinicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_casos_clinicos_categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_casos_clinicos_guias_clinicas_GuiaClinicaId",
                        column: x => x.GuiaClinicaId,
                        principalTable: "guias_clinicas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_casos_clinicos_usuarios_CreadoPorId",
                        column: x => x.CreadoPorId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dispositivos_push",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    Token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Plataforma = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "android"),
                    Proveedor = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "expo"),
                    DispositivoId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    NombreDispositivo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Modelo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    SistemaOperativo = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    AppVersion = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Ambiente = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "production"),
                    PermisosOtorgados = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    UltimoRegistro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    UltimoEnvioExitoso = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    UltimoError = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    UltimoTicketId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dispositivos_push", x => x.Id);
                    table.ForeignKey(
                        name: "FK_dispositivos_push_usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pacientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    MedicoResponsableId = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Apellido = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Documento = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    HistoriaClinica = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Sexo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FechaNacimiento = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pacientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pacientes_empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "empresas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_pacientes_usuarios_MedicoResponsableId",
                        column: x => x.MedicoResponsableId,
                        principalTable: "usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "reglas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HallazgoId = table.Column<int>(type: "integer", nullable: false),
                    RecomendacionId = table.Column<int>(type: "integer", nullable: false),
                    Prioridad = table.Column<int>(type: "integer", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reglas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reglas_hallazgos_HallazgoId",
                        column: x => x.HallazgoId,
                        principalTable: "hallazgos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reglas_recomendaciones_RecomendacionId",
                        column: x => x.RecomendacionId,
                        principalTable: "recomendaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "versiones_algoritmo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AlgoritmoId = table.Column<int>(type: "integer", nullable: false),
                    NumeroVersion = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Estado = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "borrador"),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    FechaEstado = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    PublicadoPorId = table.Column<int>(type: "integer", nullable: true),
                    NotasCambio = table.Column<string>(type: "text", nullable: true),
                    ValidacionCompleta = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ErroresValidacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_versiones_algoritmo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_versiones_algoritmo_algoritmos_AlgoritmoId",
                        column: x => x.AlgoritmoId,
                        principalTable: "algoritmos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_versiones_algoritmo_usuarios_PublicadoPorId",
                        column: x => x.PublicadoPorId,
                        principalTable: "usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "opciones_respuesta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CasoId = table.Column<int>(type: "integer", nullable: false),
                    Letra = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    Texto = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    EsCorrecta = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Justificacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opciones_respuesta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_opciones_respuesta_casos_clinicos_CasoId",
                        column: x => x.CasoId,
                        principalTable: "casos_clinicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "eventos_clinicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    MedicoId = table.Column<int>(type: "integer", nullable: false),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    TipoEvento = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Subtipo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ValorPrincipal = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Unidad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Origen = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "simulado"),
                    Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "recibido"),
                    EsCritico = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    FechaEvento = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    Procesado = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    PayloadJson = table.Column<string>(type: "text", nullable: true),
                    Observaciones = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_eventos_clinicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_eventos_clinicos_pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_eventos_clinicos_usuarios_CreadoPorId",
                        column: x => x.CreadoPorId,
                        principalTable: "usuarios",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_eventos_clinicos_usuarios_MedicoId",
                        column: x => x.MedicoId,
                        principalTable: "usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "nodos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VersionId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    Contenido = table.Column<string>(type: "text", nullable: false),
                    EsInicio = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    EsTerminal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    OrdenVisual = table.Column<int>(type: "integer", nullable: true),
                    PosicionX = table.Column<int>(type: "integer", nullable: true),
                    PosicionY = table.Column<int>(type: "integer", nullable: true),
                    Icono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nodos", x => x.Id);
                    table.CheckConstraint("CHK_nodos_tipo", "\"Tipo\" IN ('single_choice', 'multi_choice', 'numeric_input', 'date_input', 'boolean', 'text_input', 'result', 'info', 'decision', 'computed', 'alert')");
                    table.ForeignKey(
                        name: "FK_nodos_versiones_algoritmo_VersionId",
                        column: x => x.VersionId,
                        principalTable: "versiones_algoritmo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "validaciones_version",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VersionId = table.Column<int>(type: "integer", nullable: false),
                    FechaValidacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    EsValida = table.Column<bool>(type: "boolean", nullable: false),
                    Errores = table.Column<string>(type: "text", nullable: true),
                    Advertencias = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_validaciones_version", x => x.Id);
                    table.ForeignKey(
                        name: "FK_validaciones_version_versiones_algoritmo_VersionId",
                        column: x => x.VersionId,
                        principalTable: "versiones_algoritmo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "respuestas_usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    CasoId = table.Column<int>(type: "integer", nullable: false),
                    OpcionSeleccionadaId = table.Column<int>(type: "integer", nullable: false),
                    EsCorrecta = table.Column<bool>(type: "boolean", nullable: false),
                    FechaRespuesta = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_respuestas_usuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_respuestas_usuario_casos_clinicos_CasoId",
                        column: x => x.CasoId,
                        principalTable: "casos_clinicos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_respuestas_usuario_opciones_respuesta_OpcionSeleccionadaId",
                        column: x => x.OpcionSeleccionadaId,
                        principalTable: "opciones_respuesta",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_respuestas_usuario_usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "alertas_clinicas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EventoClinicoId = table.Column<int>(type: "integer", nullable: false),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    MedicoId = table.Column<int>(type: "integer", nullable: false),
                    TipoAlerta = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Titulo = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Mensaje = table.Column<string>(type: "text", nullable: false),
                    Nivel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "media"),
                    Leida = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Resuelta = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    FechaLectura = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    FechaResolucion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ResumenRecomendaciones = table.Column<string>(type: "text", nullable: true),
                    HallazgoClave = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AlgoritmoSugeridoId = table.Column<int>(type: "integer", nullable: true),
                    DatosAccionJson = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alertas_clinicas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_alertas_clinicas_algoritmos_AlgoritmoSugeridoId",
                        column: x => x.AlgoritmoSugeridoId,
                        principalTable: "algoritmos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_alertas_clinicas_eventos_clinicos_EventoClinicoId",
                        column: x => x.EventoClinicoId,
                        principalTable: "eventos_clinicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_alertas_clinicas_pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "pacientes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_alertas_clinicas_usuarios_MedicoId",
                        column: x => x.MedicoId,
                        principalTable: "usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "bloques_contenido",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NodoId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Contenido = table.Column<string>(type: "text", nullable: false),
                    Condicion = table.Column<string>(type: "text", nullable: true),
                    Orden = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    ColorFondo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Icono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bloques_contenido", x => x.Id);
                    table.CheckConstraint("CHK_bloques_tipo", "\"Tipo\" IN ('texto', 'tratamiento', 'alerta', 'bala', 'titulo', 'divisor', 'medicamento', 'imagen')");
                    table.ForeignKey(
                        name: "FK_bloques_contenido_nodos_NodoId",
                        column: x => x.NodoId,
                        principalTable: "nodos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "opciones_nodo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NodoId = table.Column<int>(type: "integer", nullable: false),
                    Etiqueta = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Valor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Icono = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Color = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Orden = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    PuntosAsignados = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opciones_nodo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_opciones_nodo_nodos_NodoId",
                        column: x => x.NodoId,
                        principalTable: "nodos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "reglas_logica",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NodoId = table.Column<int>(type: "integer", nullable: false),
                    Prioridad = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Condicion = table.Column<string>(type: "text", nullable: false),
                    NodoDestino = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reglas_logica", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reglas_logica_nodos_NodoDestino",
                        column: x => x.NodoDestino,
                        principalTable: "nodos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reglas_logica_nodos_NodoId",
                        column: x => x.NodoId,
                        principalTable: "nodos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sesiones_algoritmo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AlgoritmoId = table.Column<int>(type: "integer", nullable: false),
                    VersionId = table.Column<int>(type: "integer", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    PacienteRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NodoActualId = table.Column<int>(type: "integer", nullable: true),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "en_progreso"),
                    FechaInicio = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    FechaUltimaActividad = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    FechaCompletado = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ResultadoFinal = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sesiones_algoritmo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sesiones_algoritmo_algoritmos_AlgoritmoId",
                        column: x => x.AlgoritmoId,
                        principalTable: "algoritmos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_sesiones_algoritmo_nodos_NodoActualId",
                        column: x => x.NodoActualId,
                        principalTable: "nodos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_sesiones_algoritmo_usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sesiones_algoritmo_versiones_algoritmo_VersionId",
                        column: x => x.VersionId,
                        principalTable: "versiones_algoritmo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "transiciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NodoOrigen = table.Column<int>(type: "integer", nullable: false),
                    NodoDestino = table.Column<int>(type: "integer", nullable: false),
                    TipoTransicion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "simple"),
                    OpcionId = table.Column<int>(type: "integer", nullable: true),
                    Condicion = table.Column<string>(type: "text", nullable: true),
                    Prioridad = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transiciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_transiciones_nodos_NodoDestino",
                        column: x => x.NodoDestino,
                        principalTable: "nodos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_transiciones_nodos_NodoOrigen",
                        column: x => x.NodoOrigen,
                        principalTable: "nodos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_transiciones_opciones_nodo_OpcionId",
                        column: x => x.OpcionId,
                        principalTable: "opciones_nodo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "contexto_ejecucion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SesionId = table.Column<int>(type: "integer", nullable: false),
                    NodoComputedId = table.Column<int>(type: "integer", nullable: true),
                    NombreVariable = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Valor = table.Column<string>(type: "text", nullable: false),
                    FechaCalculo = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contexto_ejecucion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_contexto_ejecucion_nodos_NodoComputedId",
                        column: x => x.NodoComputedId,
                        principalTable: "nodos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contexto_ejecucion_sesiones_algoritmo_SesionId",
                        column: x => x.SesionId,
                        principalTable: "sesiones_algoritmo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "respuestas_sesion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SesionId = table.Column<int>(type: "integer", nullable: false),
                    NodoId = table.Column<int>(type: "integer", nullable: false),
                    Respuesta = table.Column<string>(type: "text", nullable: false),
                    FechaRespuesta = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "NOW()"),
                    NumeroIntento = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Invalidada = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    PuntosAsignados = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_respuestas_sesion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_respuestas_sesion_nodos_NodoId",
                        column: x => x.NodoId,
                        principalTable: "nodos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_respuestas_sesion_sesiones_algoritmo_SesionId",
                        column: x => x.SesionId,
                        principalTable: "sesiones_algoritmo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IDX_alertas_medico_estado",
                table: "alertas_clinicas",
                columns: new[] { "MedicoId", "Leida", "Resuelta", "FechaCreacion" });

            migrationBuilder.CreateIndex(
                name: "IDX_alertas_paciente_fecha",
                table: "alertas_clinicas",
                columns: new[] { "PacienteId", "FechaCreacion" });

            migrationBuilder.CreateIndex(
                name: "IX_alertas_clinicas_AlgoritmoSugeridoId",
                table: "alertas_clinicas",
                column: "AlgoritmoSugeridoId");

            migrationBuilder.CreateIndex(
                name: "IX_alertas_clinicas_EventoClinicoId",
                table: "alertas_clinicas",
                column: "EventoClinicoId");

            migrationBuilder.CreateIndex(
                name: "IDX_algoritmos_categoria",
                table: "algoritmos",
                columns: new[] { "CategoriaId", "Activo" });

            migrationBuilder.CreateIndex(
                name: "IX_algoritmos_CreadoPorId",
                table: "algoritmos",
                column: "CreadoPorId");

            migrationBuilder.CreateIndex(
                name: "IDX_auditoria_entidad",
                table: "auditoria_cambios",
                columns: new[] { "TipoEntidad", "EntidadId" });

            migrationBuilder.CreateIndex(
                name: "IDX_auditoria_usuario",
                table: "auditoria_cambios",
                columns: new[] { "UsuarioId", "FechaAccion" });

            migrationBuilder.CreateIndex(
                name: "IDX_bloques_nodo",
                table: "bloques_contenido",
                column: "NodoId");

            migrationBuilder.CreateIndex(
                name: "idx_casos_categoria",
                table: "casos_clinicos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_casos_clinicos_CreadoPorId",
                table: "casos_clinicos",
                column: "CreadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_casos_clinicos_GuiaClinicaId",
                table: "casos_clinicos",
                column: "GuiaClinicaId");

            migrationBuilder.CreateIndex(
                name: "IX_contexto_ejecucion_NodoComputedId",
                table: "contexto_ejecucion",
                column: "NodoComputedId");

            migrationBuilder.CreateIndex(
                name: "UQ_contexto_variable",
                table: "contexto_ejecucion",
                columns: new[] { "SesionId", "NombreVariable" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_dispositivos_push_usuario_estado",
                table: "dispositivos_push",
                columns: new[] { "UsuarioId", "Activo", "PermisosOtorgados" });

            migrationBuilder.CreateIndex(
                name: "IDX_dispositivos_push_usuario_plataforma",
                table: "dispositivos_push",
                columns: new[] { "UsuarioId", "Plataforma", "Ambiente" });

            migrationBuilder.CreateIndex(
                name: "UQ_dispositivos_push_token",
                table: "dispositivos_push",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_eventos_medico_estado",
                table: "eventos_clinicos",
                columns: new[] { "MedicoId", "Estado", "FechaEvento" });

            migrationBuilder.CreateIndex(
                name: "IDX_eventos_paciente_fecha",
                table: "eventos_clinicos",
                columns: new[] { "PacienteId", "FechaEvento" });

            migrationBuilder.CreateIndex(
                name: "IX_eventos_clinicos_CreadoPorId",
                table: "eventos_clinicos",
                column: "CreadoPorId");

            migrationBuilder.CreateIndex(
                name: "idx_hallazgos_nombre",
                table: "hallazgos",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IDX_nodos_version_inicio",
                table: "nodos",
                columns: new[] { "VersionId", "EsInicio" });

            migrationBuilder.CreateIndex(
                name: "IDX_nodos_version_tipo",
                table: "nodos",
                columns: new[] { "VersionId", "Tipo" });

            migrationBuilder.CreateIndex(
                name: "IDX_opciones_nodo_id",
                table: "opciones_nodo",
                column: "NodoId");

            migrationBuilder.CreateIndex(
                name: "UQ_opciones_valor",
                table: "opciones_nodo",
                columns: new[] { "NodoId", "Valor" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_opciones_letra",
                table: "opciones_respuesta",
                columns: new[] { "CasoId", "Letra" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_pacientes_medico_activo",
                table: "pacientes",
                columns: new[] { "MedicoResponsableId", "Activo" });

            migrationBuilder.CreateIndex(
                name: "UQ_pacientes_empresa_documento",
                table: "pacientes",
                columns: new[] { "EmpresaId", "Documento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_recomendaciones_titulo",
                table: "recomendaciones",
                column: "Titulo");

            migrationBuilder.CreateIndex(
                name: "IX_recomendaciones_GuiaId",
                table: "recomendaciones",
                column: "GuiaId");

            migrationBuilder.CreateIndex(
                name: "idx_reglas_hallazgo",
                table: "reglas",
                column: "HallazgoId");

            migrationBuilder.CreateIndex(
                name: "IX_reglas_RecomendacionId",
                table: "reglas",
                column: "RecomendacionId");

            migrationBuilder.CreateIndex(
                name: "IDX_reglas_nodo",
                table: "reglas_logica",
                columns: new[] { "NodoId", "Prioridad" });

            migrationBuilder.CreateIndex(
                name: "IX_reglas_logica_NodoDestino",
                table: "reglas_logica",
                column: "NodoDestino");

            migrationBuilder.CreateIndex(
                name: "IDX_respuestas_sesion_nodo",
                table: "respuestas_sesion",
                columns: new[] { "SesionId", "NodoId" });

            migrationBuilder.CreateIndex(
                name: "IX_respuestas_sesion_NodoId",
                table: "respuestas_sesion",
                column: "NodoId");

            migrationBuilder.CreateIndex(
                name: "IX_respuestas_usuario_CasoId",
                table: "respuestas_usuario",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_respuestas_usuario_OpcionSeleccionadaId",
                table: "respuestas_usuario",
                column: "OpcionSeleccionadaId");

            migrationBuilder.CreateIndex(
                name: "UQ_respuesta_unica",
                table: "respuestas_usuario",
                columns: new[] { "UsuarioId", "CasoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IDX_sesiones_algoritmo",
                table: "sesiones_algoritmo",
                column: "AlgoritmoId");

            migrationBuilder.CreateIndex(
                name: "IDX_sesiones_usuario_estado",
                table: "sesiones_algoritmo",
                columns: new[] { "UsuarioId", "Estado" });

            migrationBuilder.CreateIndex(
                name: "IX_sesiones_algoritmo_NodoActualId",
                table: "sesiones_algoritmo",
                column: "NodoActualId");

            migrationBuilder.CreateIndex(
                name: "IX_sesiones_algoritmo_VersionId",
                table: "sesiones_algoritmo",
                column: "VersionId");

            migrationBuilder.CreateIndex(
                name: "IDX_transiciones_destino",
                table: "transiciones",
                column: "NodoDestino");

            migrationBuilder.CreateIndex(
                name: "IDX_transiciones_origen",
                table: "transiciones",
                column: "NodoOrigen");

            migrationBuilder.CreateIndex(
                name: "IX_transiciones_OpcionId",
                table: "transiciones",
                column: "OpcionId");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_EmpresaId",
                table: "usuarios",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_validaciones_version_VersionId",
                table: "validaciones_version",
                column: "VersionId");

            migrationBuilder.CreateIndex(
                name: "IDX_versiones_estado",
                table: "versiones_algoritmo",
                columns: new[] { "Estado", "AlgoritmoId" });

            migrationBuilder.CreateIndex(
                name: "IX_versiones_algoritmo_PublicadoPorId",
                table: "versiones_algoritmo",
                column: "PublicadoPorId");

            migrationBuilder.CreateIndex(
                name: "UQ_versiones_algoritmo",
                table: "versiones_algoritmo",
                columns: new[] { "AlgoritmoId", "NumeroVersion" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "alertas_clinicas");

            migrationBuilder.DropTable(
                name: "auditoria_cambios");

            migrationBuilder.DropTable(
                name: "bloques_contenido");

            migrationBuilder.DropTable(
                name: "contexto_ejecucion");

            migrationBuilder.DropTable(
                name: "dispositivos_push");

            migrationBuilder.DropTable(
                name: "reglas");

            migrationBuilder.DropTable(
                name: "reglas_logica");

            migrationBuilder.DropTable(
                name: "respuestas_sesion");

            migrationBuilder.DropTable(
                name: "respuestas_usuario");

            migrationBuilder.DropTable(
                name: "transiciones");

            migrationBuilder.DropTable(
                name: "validaciones_version");

            migrationBuilder.DropTable(
                name: "eventos_clinicos");

            migrationBuilder.DropTable(
                name: "hallazgos");

            migrationBuilder.DropTable(
                name: "recomendaciones");

            migrationBuilder.DropTable(
                name: "sesiones_algoritmo");

            migrationBuilder.DropTable(
                name: "opciones_respuesta");

            migrationBuilder.DropTable(
                name: "opciones_nodo");

            migrationBuilder.DropTable(
                name: "pacientes");

            migrationBuilder.DropTable(
                name: "casos_clinicos");

            migrationBuilder.DropTable(
                name: "nodos");

            migrationBuilder.DropTable(
                name: "guias_clinicas");

            migrationBuilder.DropTable(
                name: "versiones_algoritmo");

            migrationBuilder.DropTable(
                name: "algoritmos");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "empresas");
        }
    }
}
