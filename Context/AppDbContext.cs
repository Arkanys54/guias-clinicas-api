using GuiasClinicasAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // ── Tablas existentes ──────────────────────────────────────────────
        public DbSet<GuiaClinica> GuiasClinicas { get; set; }
        public DbSet<Recomendaciones> Recomendaciones { get; set; }
        public DbSet<Hallazgos> Hallazgos { get; set; }
        public DbSet<Reglas> Reglas { get; set; }
        public DbSet<Empresas> Empresas { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }

        // ── Nuevas tablas ──────────────────────────────────────────────────
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<CasosClinicos> CasosClinicos { get; set; }
        public DbSet<OpcionesRespuesta> OpcionesRespuesta { get; set; }
        public DbSet<RespuestasUsuario> RespuestasUsuario { get; set; }
        public DbSet<Algoritmos> Algoritmos { get; set; }
        public DbSet<VersionesAlgoritmo> VersionesAlgoritmo { get; set; }
        public DbSet<Nodos> Nodos { get; set; }
        public DbSet<OpcionesNodo> OpcionesNodo { get; set; }
        public DbSet<Transiciones> Transiciones { get; set; }
        public DbSet<BloquesContenido> BloquesContenido { get; set; }
        public DbSet<ReglasLogica> ReglasLogica { get; set; }
        public DbSet<SesionesAlgoritmo> SesionesAlgoritmo { get; set; }
        public DbSet<RespuestasSesion> RespuestasSesion { get; set; }
        public DbSet<ContextoEjecucion> ContextoEjecucion { get; set; }
        public DbSet<ValidacionesVersion> ValidacionesVersion { get; set; }
        public DbSet<AuditoriaCambios> AuditoriaCambios { get; set; }
        public DbSet<Pacientes> Pacientes { get; set; }
        public DbSet<EventosClinicos> EventosClinicos { get; set; }
        public DbSet<AlertasClinicas> AlertasClinicas { get; set; }
        public DbSet<DispositivosPush> DispositivosPush { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── GuiasClinicas ──────────────────────────────────────────────
            modelBuilder.Entity<GuiaClinica>(entity =>
            {
                entity.ToTable("guias_clinicas");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo).HasMaxLength(255).IsRequired();
                entity.Property(e => e.NivelEvidencia).HasMaxLength(20);
                entity.Property(e => e.FechaActualizacion).HasDefaultValueSql("NOW()");
            });

            // ── Recomendaciones ────────────────────────────────────────────
            modelBuilder.Entity<Recomendaciones>(entity =>
            {
                entity.ToTable("recomendaciones");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Texto).IsRequired();

                entity.HasOne(r => r.GuiaClinica)
                      .WithMany(g => g.Recomendaciones)
                      .HasForeignKey(r => r.GuiaId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(r => r.Titulo).HasDatabaseName("idx_recomendaciones_titulo");
            });

            // ── Hallazgos ──────────────────────────────────────────────────
            modelBuilder.Entity<Hallazgos>(entity =>
            {
                entity.ToTable("hallazgos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(255).IsRequired();

                entity.HasIndex(h => h.Nombre).HasDatabaseName("idx_hallazgos_nombre");
            });

            // ── Reglas (N:M) ───────────────────────────────────────────────
            modelBuilder.Entity<Reglas>(entity =>
            {
                entity.ToTable("reglas");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Prioridad).HasDefaultValue(1);

                entity.HasOne(r => r.Hallazgo)
                      .WithMany(h => h.Reglas)
                      .HasForeignKey(r => r.HallazgoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Recomendacion)
                      .WithMany(rec => rec.Reglas)
                      .HasForeignKey(r => r.RecomendacionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(r => r.HallazgoId).HasDatabaseName("idx_reglas_hallazgo");
            });

            // ── Empresas ───────────────────────────────────────────────────
            modelBuilder.Entity<Empresas>(entity =>
            {
                entity.ToTable("empresas");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(255).IsRequired();
                entity.Property(e => e.NIT).HasMaxLength(50);
                entity.Property(e => e.Direccion).HasMaxLength(500);
                entity.Property(e => e.Telefono).HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.Activa).HasDefaultValue(true);
                entity.Property(e => e.FechaRegistro).HasDefaultValueSql("NOW()");
            });

            // ── Usuarios ───────────────────────────────────────────────────
            modelBuilder.Entity<Usuarios>(entity =>
            {
                entity.ToTable("usuarios");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Apellido).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
                entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
                entity.Property(e => e.Rol).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Activo).HasDefaultValue(true);
                entity.Property(e => e.FechaRegistro).HasDefaultValueSql("NOW()");

                entity.HasOne(u => u.Empresa)
                      .WithMany(e => e.Usuarios)
                      .HasForeignKey(u => u.EmpresaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── DispositivosPush ──────────────────────────────────────────
            modelBuilder.Entity<DispositivosPush>(entity =>
            {
                entity.ToTable("dispositivos_push");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Token).HasMaxLength(500).IsRequired();
                entity.Property(e => e.Plataforma).HasMaxLength(30).IsRequired().HasDefaultValue("android");
                entity.Property(e => e.Proveedor).HasMaxLength(30).IsRequired().HasDefaultValue("expo");
                entity.Property(e => e.DispositivoId).HasMaxLength(255);
                entity.Property(e => e.NombreDispositivo).HasMaxLength(150);
                entity.Property(e => e.Modelo).HasMaxLength(120);
                entity.Property(e => e.SistemaOperativo).HasMaxLength(80);
                entity.Property(e => e.AppVersion).HasMaxLength(40);
                entity.Property(e => e.Ambiente).HasMaxLength(20).IsRequired().HasDefaultValue("production");
                entity.Property(e => e.PermisosOtorgados).HasDefaultValue(true);
                entity.Property(e => e.Activo).HasDefaultValue(true);
                entity.Property(e => e.FechaRegistro).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UltimoRegistro).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UltimoError).HasMaxLength(500);
                entity.Property(e => e.UltimoTicketId).HasMaxLength(200);

                entity.HasOne(e => e.Usuario)
                      .WithMany(u => u.DispositivosPushRegistrados)
                      .HasForeignKey(e => e.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.Token)
                      .IsUnique()
                      .HasDatabaseName("UQ_dispositivos_push_token");

                entity.HasIndex(e => new { e.UsuarioId, e.Activo, e.PermisosOtorgados })
                      .HasDatabaseName("IDX_dispositivos_push_usuario_estado");

                entity.HasIndex(e => new { e.UsuarioId, e.Plataforma, e.Ambiente })
                      .HasDatabaseName("IDX_dispositivos_push_usuario_plataforma");
            });

            // ── Categorias ─────────────────────────────────────────────────
            modelBuilder.Entity<Categorias>(entity =>
            {
                entity.ToTable("categorias");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.Icono).HasMaxLength(10);
                entity.Property(e => e.Activa).HasDefaultValue(true);
            });

            // ── CasosClinicos ──────────────────────────────────────────────
            modelBuilder.Entity<CasosClinicos>(entity =>
            {
                entity.ToTable("casos_clinicos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Titulo).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Enfoque).HasMaxLength(255);
                entity.Property(e => e.Premisa).IsRequired();
                entity.Property(e => e.Pregunta).HasMaxLength(500).IsRequired();
                entity.Property(e => e.ImagenTipo).HasMaxLength(50);
                entity.Property(e => e.Dificultad).HasMaxLength(20);
                entity.Property(e => e.Activo).HasDefaultValue(true);
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("NOW()");

                entity.HasOne(c => c.Categoria)
                      .WithMany(cat => cat.CasosClinicos)
                      .HasForeignKey(c => c.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.CreadoPor)
                      .WithMany()
                      .HasForeignKey(c => c.CreadoPorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(c => c.CategoriaId).HasDatabaseName("idx_casos_categoria");
            });

            // ── OpcionesRespuesta ──────────────────────────────────────────
            modelBuilder.Entity<OpcionesRespuesta>(entity =>
            {
                entity.ToTable("opciones_respuesta");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Letra).HasMaxLength(1).IsRequired();
                entity.Property(e => e.Texto).HasMaxLength(500).IsRequired();
                entity.Property(e => e.EsCorrecta).HasDefaultValue(false);

                entity.HasOne(o => o.Caso)
                      .WithMany(c => c.Opciones)
                      .HasForeignKey(o => o.CasoId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Unicidad: no puede haber dos letras iguales para el mismo caso
                entity.HasIndex(o => new { o.CasoId, o.Letra })
                      .IsUnique()
                      .HasDatabaseName("UQ_opciones_letra");
            });

            // ── RespuestasUsuario ──────────────────────────────────────────
            modelBuilder.Entity<RespuestasUsuario>(entity =>
            {
                entity.ToTable("respuestas_usuario");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FechaRespuesta).HasDefaultValueSql("NOW()");

                entity.HasOne(r => r.Usuario)
                      .WithMany()
                      .HasForeignKey(r => r.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Caso)
                      .WithMany(c => c.Respuestas)
                      .HasForeignKey(r => r.CasoId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(r => r.OpcionSeleccionada)
                      .WithMany(o => o.Respuestas)
                      .HasForeignKey(r => r.OpcionSeleccionadaId)
                      .OnDelete(DeleteBehavior.NoAction);

                // Un usuario responde cada caso una sola vez
                entity.HasIndex(r => new { r.UsuarioId, r.CasoId })
                      .IsUnique()
                      .HasDatabaseName("UQ_respuesta_unica");
            });

            // ── Algoritmos ─────────────────────────────────────────────────
            modelBuilder.Entity<Algoritmos>(entity =>
            {
                entity.ToTable("algoritmos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Icono).HasMaxLength(50);
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("NOW()");
                entity.Property(e => e.Activo).HasDefaultValue(true);

                entity.HasOne(e => e.Categoria)
                      .WithMany()
                      .HasForeignKey(e => e.CategoriaId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.CreadoPor)
                      .WithMany()
                      .HasForeignKey(e => e.CreadoPorId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.CategoriaId, e.Activo })
                      .HasDatabaseName("IDX_algoritmos_categoria");
            });

            // ── VersionesAlgoritmo ────────────────────────────────────────
            modelBuilder.Entity<VersionesAlgoritmo>(entity =>
            {
                entity.ToTable("versiones_algoritmo");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Estado).HasMaxLength(50).IsRequired().HasDefaultValue("borrador");
                entity.Property(e => e.NumeroVersion).HasDefaultValue(1);
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("NOW()");
                entity.Property(e => e.FechaEstado).HasDefaultValueSql("NOW()");
                entity.Property(e => e.ValidacionCompleta).HasDefaultValue(false);

                entity.HasOne(e => e.Algoritmo)
                      .WithMany(a => a.Versiones)
                      .HasForeignKey(e => e.AlgoritmoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.PublicadoPor)
                      .WithMany()
                      .HasForeignKey(e => e.PublicadoPorId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.AlgoritmoId, e.NumeroVersion })
                      .IsUnique()
                      .HasDatabaseName("UQ_versiones_algoritmo");

                entity.HasIndex(e => new { e.Estado, e.AlgoritmoId })
                      .HasDatabaseName("IDX_versiones_estado");
            });

            // ── Nodos ──────────────────────────────────────────────────────
            modelBuilder.Entity<Nodos>(entity =>
            {
                entity.ToTable("nodos", t =>
                {
                    t.HasCheckConstraint(
                        "CHK_nodos_tipo",
                        "\"Tipo\" IN ('single_choice', 'multi_choice', 'numeric_input', 'date_input', 'boolean', 'text_input', 'result', 'info', 'decision', 'computed', 'alert')");
                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Tipo).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Nombre).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Contenido).IsRequired();
                entity.Property(e => e.Icono).HasMaxLength(50);
                entity.Property(e => e.Color).HasMaxLength(20);
                entity.Property(e => e.EsInicio).HasDefaultValue(false);
                entity.Property(e => e.EsTerminal).HasDefaultValue(false);

                entity.HasOne(e => e.Version)
                      .WithMany(v => v.Nodos)
                      .HasForeignKey(e => e.VersionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.VersionId, e.Tipo })
                      .HasDatabaseName("IDX_nodos_version_tipo");

                entity.HasIndex(e => new { e.VersionId, e.EsInicio })
                      .HasDatabaseName("IDX_nodos_version_inicio");
            });

            // ── OpcionesNodo ───────────────────────────────────────────────
            modelBuilder.Entity<OpcionesNodo>(entity =>
            {
                entity.ToTable("opciones_nodo");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Etiqueta).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Valor).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.Icono).HasMaxLength(50);
                entity.Property(e => e.Color).HasMaxLength(20);
                entity.Property(e => e.Orden).HasDefaultValue(1);

                entity.HasOne(e => e.Nodo)
                      .WithMany(n => n.Opciones)
                      .HasForeignKey(e => e.NodoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.NodoId)
                      .HasDatabaseName("IDX_opciones_nodo_id");

                entity.HasIndex(e => new { e.NodoId, e.Valor })
                      .IsUnique()
                      .HasDatabaseName("UQ_opciones_valor");
            });

            // ── Transiciones ───────────────────────────────────────────────
            modelBuilder.Entity<Transiciones>(entity =>
            {
                entity.ToTable("transiciones");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TipoTransicion).HasMaxLength(50).IsRequired().HasDefaultValue("simple");
                entity.Property(e => e.Prioridad).HasDefaultValue(1);
                entity.Property(e => e.Descripcion).HasMaxLength(500);

                entity.HasOne(e => e.NodoOrigenNodo)
                      .WithMany(n => n.TransicionesOrigen)
                      .HasForeignKey(e => e.NodoOrigen)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.NodoDestinoNodo)
                      .WithMany(n => n.TransicionesDestino)
                      .HasForeignKey(e => e.NodoDestino)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Opcion)
                      .WithMany(o => o.Transiciones)
                      .HasForeignKey(e => e.OpcionId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => e.NodoOrigen)
                      .HasDatabaseName("IDX_transiciones_origen");

                entity.HasIndex(e => e.NodoDestino)
                      .HasDatabaseName("IDX_transiciones_destino");
            });

            // ── BloquesContenido ───────────────────────────────────────────
            modelBuilder.Entity<BloquesContenido>(entity =>
            {
                entity.ToTable("bloques_contenido", t =>
                {
                    t.HasCheckConstraint(
                        "CHK_bloques_tipo",
                        "\"Tipo\" IN ('texto', 'tratamiento', 'alerta', 'bala', 'titulo', 'divisor', 'medicamento', 'imagen')");
                });

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Tipo).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Contenido).IsRequired();
                entity.Property(e => e.ColorFondo).HasMaxLength(20);
                entity.Property(e => e.Icono).HasMaxLength(50);
                entity.Property(e => e.Orden).HasDefaultValue(1);

                entity.HasOne(e => e.Nodo)
                      .WithMany(n => n.BloquesContenido)
                      .HasForeignKey(e => e.NodoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.NodoId)
                      .HasDatabaseName("IDX_bloques_nodo");
            });

            // ── ReglasLogica ───────────────────────────────────────────────
            modelBuilder.Entity<ReglasLogica>(entity =>
            {
                entity.ToTable("reglas_logica");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Prioridad).HasDefaultValue(1);
                entity.Property(e => e.Condicion).IsRequired();
                entity.Property(e => e.Descripcion).HasMaxLength(500);

                entity.HasOne(e => e.Nodo)
                      .WithMany(n => n.Reglas)
                      .HasForeignKey(e => e.NodoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.NodoDestinoNodo)
                      .WithMany(n => n.ReglaComoDestino)
                      .HasForeignKey(e => e.NodoDestino)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.NodoId, e.Prioridad })
                      .HasDatabaseName("IDX_reglas_nodo");
            });

            // ── SesionesAlgoritmo ──────────────────────────────────────────
            modelBuilder.Entity<SesionesAlgoritmo>(entity =>
            {
                entity.ToTable("sesiones_algoritmo");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PacienteRef).HasMaxLength(100);
                entity.Property(e => e.Estado).HasMaxLength(20).IsRequired().HasDefaultValue("en_progreso");
                entity.Property(e => e.FechaInicio).HasDefaultValueSql("NOW()");
                entity.Property(e => e.FechaUltimaActividad).HasDefaultValueSql("NOW()");

                entity.HasOne(e => e.Algoritmo)
                      .WithMany(a => a.Sesiones)
                      .HasForeignKey(e => e.AlgoritmoId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Version)
                      .WithMany(v => v.Sesiones)
                      .HasForeignKey(e => e.VersionId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Usuario)
                      .WithMany()
                      .HasForeignKey(e => e.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.NodoActual)
                      .WithMany(n => n.SesionesActuales)
                      .HasForeignKey(e => e.NodoActualId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.UsuarioId, e.Estado })
                      .HasDatabaseName("IDX_sesiones_usuario_estado");

                entity.HasIndex(e => e.AlgoritmoId)
                      .HasDatabaseName("IDX_sesiones_algoritmo");
            });

            // ── RespuestasSesion ───────────────────────────────────────────
            modelBuilder.Entity<RespuestasSesion>(entity =>
            {
                entity.ToTable("respuestas_sesion");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Respuesta).IsRequired();
                entity.Property(e => e.FechaRespuesta).HasDefaultValueSql("NOW()");
                entity.Property(e => e.NumeroIntento).HasDefaultValue(1);
                entity.Property(e => e.Invalidada).HasDefaultValue(false);

                entity.HasOne(e => e.Sesion)
                      .WithMany(s => s.Respuestas)
                      .HasForeignKey(e => e.SesionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Nodo)
                      .WithMany(n => n.RespuestasSesion)
                      .HasForeignKey(e => e.NodoId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.SesionId, e.NodoId })
                      .HasDatabaseName("IDX_respuestas_sesion_nodo");
            });

            // ── ContextoEjecucion ──────────────────────────────────────────
            modelBuilder.Entity<ContextoEjecucion>(entity =>
            {
                entity.ToTable("contexto_ejecucion");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NombreVariable).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Valor).IsRequired();
                entity.Property(e => e.FechaCalculo).HasDefaultValueSql("NOW()");

                entity.HasOne(e => e.Sesion)
                      .WithMany(s => s.Contexto)
                      .HasForeignKey(e => e.SesionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.NodoComputed)
                      .WithMany(n => n.ContextosCalculados)
                      .HasForeignKey(e => e.NodoComputedId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.SesionId, e.NombreVariable })
                      .IsUnique()
                      .HasDatabaseName("UQ_contexto_variable");
            });

            // ── ValidacionesVersion ────────────────────────────────────────
            modelBuilder.Entity<ValidacionesVersion>(entity =>
            {
                entity.ToTable("validaciones_version");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FechaValidacion).HasDefaultValueSql("NOW()");

                entity.HasOne(e => e.Version)
                      .WithMany(v => v.Validaciones)
                      .HasForeignKey(e => e.VersionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── AuditoriaCambios ───────────────────────────────────────────
            modelBuilder.Entity<AuditoriaCambios>(entity =>
            {
                entity.ToTable("auditoria_cambios");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TipoEntidad).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Accion).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.FechaAccion).HasDefaultValueSql("NOW()");

                entity.HasOne(e => e.Usuario)
                      .WithMany()
                      .HasForeignKey(e => e.UsuarioId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.TipoEntidad, e.EntidadId })
                      .HasDatabaseName("IDX_auditoria_entidad");

                entity.HasIndex(e => new { e.UsuarioId, e.FechaAccion })
                      .HasDatabaseName("IDX_auditoria_usuario");
            });

            // ── Pacientes ──────────────────────────────────────────────────
            modelBuilder.Entity<Pacientes>(entity =>
            {
                entity.ToTable("pacientes");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Apellido).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Documento).HasMaxLength(50).IsRequired();
                entity.Property(e => e.HistoriaClinica).HasMaxLength(50);
                entity.Property(e => e.Sexo).HasMaxLength(20);
                entity.Property(e => e.Activo).HasDefaultValue(true);
                entity.Property(e => e.FechaRegistro).HasDefaultValueSql("NOW()");

                entity.HasOne(e => e.Empresa)
                      .WithMany()
                      .HasForeignKey(e => e.EmpresaId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.MedicoResponsable)
                      .WithMany()
                      .HasForeignKey(e => e.MedicoResponsableId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.EmpresaId, e.Documento })
                      .IsUnique()
                      .HasDatabaseName("UQ_pacientes_empresa_documento");

                entity.HasIndex(e => new { e.MedicoResponsableId, e.Activo })
                      .HasDatabaseName("IDX_pacientes_medico_activo");
            });

            // ── EventosClinicos ────────────────────────────────────────────
            modelBuilder.Entity<EventosClinicos>(entity =>
            {
                entity.ToTable("eventos_clinicos");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TipoEvento).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Subtipo).HasMaxLength(100);
                entity.Property(e => e.ValorPrincipal).HasMaxLength(500).IsRequired();
                entity.Property(e => e.Unidad).HasMaxLength(50);
                entity.Property(e => e.Origen).HasMaxLength(50).IsRequired().HasDefaultValue("simulado");
                entity.Property(e => e.Estado).HasMaxLength(30).IsRequired().HasDefaultValue("recibido");
                entity.Property(e => e.EsCritico).HasDefaultValue(false);
                entity.Property(e => e.FechaEvento).HasDefaultValueSql("NOW()");
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("NOW()");
                entity.Property(e => e.Procesado).HasDefaultValue(false);

                entity.HasOne(e => e.Paciente)
                      .WithMany(p => p.EventosClinicos)
                      .HasForeignKey(e => e.PacienteId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Medico)
                      .WithMany()
                      .HasForeignKey(e => e.MedicoId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.CreadoPor)
                      .WithMany()
                      .HasForeignKey(e => e.CreadoPorId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.MedicoId, e.Estado, e.FechaEvento })
                      .HasDatabaseName("IDX_eventos_medico_estado");

                entity.HasIndex(e => new { e.PacienteId, e.FechaEvento })
                      .HasDatabaseName("IDX_eventos_paciente_fecha");
            });

            // ── AlertasClinicas ────────────────────────────────────────────
            modelBuilder.Entity<AlertasClinicas>(entity =>
            {
                entity.ToTable("alertas_clinicas");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TipoAlerta).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Titulo).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Mensaje).IsRequired();
                entity.Property(e => e.Nivel).HasMaxLength(20).IsRequired().HasDefaultValue("media");
                entity.Property(e => e.Leida).HasDefaultValue(false);
                entity.Property(e => e.Resuelta).HasDefaultValue(false);
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("NOW()");
                entity.Property(e => e.HallazgoClave).HasMaxLength(100);

                entity.HasOne(e => e.EventoClinico)
                      .WithMany(ev => ev.AlertasClinicas)
                      .HasForeignKey(e => e.EventoClinicoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Paciente)
                      .WithMany(p => p.AlertasClinicas)
                      .HasForeignKey(e => e.PacienteId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.Medico)
                      .WithMany()
                      .HasForeignKey(e => e.MedicoId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(e => e.AlgoritmoSugerido)
                      .WithMany()
                      .HasForeignKey(e => e.AlgoritmoSugeridoId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(e => new { e.MedicoId, e.Leida, e.Resuelta, e.FechaCreacion })
                      .HasDatabaseName("IDX_alertas_medico_estado");

                entity.HasIndex(e => new { e.PacienteId, e.FechaCreacion })
                      .HasDatabaseName("IDX_alertas_paciente_fecha");
            });
        }
    }
}
