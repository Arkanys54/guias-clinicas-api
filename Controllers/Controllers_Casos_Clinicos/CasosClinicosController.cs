using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs;
using GuiasClinicasAPI.Models;
using GuiasClinicasAPI.DTOs.Casos_Clinicoas_DTOs;

namespace GuiasClinicasAPI.Controllers.Controllers_Casos_Clinicos
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CasosClinicosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private const int MaxImageBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedImageMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        public CasosClinicosController(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Helpers
        // ─────────────────────────────────────────────────────────────────────

        private int ObtenerUsuarioId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private static string? BytesToBase64(byte[]? datos, string? tipo) =>
            datos is { Length: > 0 }
                ? $"data:{tipo};base64,{Convert.ToBase64String(datos)}"
                : null;

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/CasosClinicos
        // Lista de tarjetas — para la app del usuario y panel admin.
        // Filtros: categoriaId, guiaClinicaId, dificultad, soloActivos, busqueda.
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<CasoClinicoResumenDto>>> GetCasosClinicos(
            [FromQuery] int? categoriaId = null,
            [FromQuery] int? guiaClinicaId = null,
            [FromQuery] string? dificultad = null,
            [FromQuery] bool soloActivos = true,
            [FromQuery] string? busqueda = null)
        {
            var query = _context.CasosClinicos
                .Include(c => c.Categoria)
                .Include(c => c.Respuestas)
                .Include(c => c.GuiaClinica)
                .AsQueryable();

            // Los usuarios solo ven casos activos
            if (soloActivos || !User.IsInRole("Admin"))
                query = query.Where(c => c.Activo);

            if (categoriaId.HasValue)
                query = query.Where(c => c.CategoriaId == categoriaId.Value);

            if (guiaClinicaId.HasValue)
                query = query.Where(c => c.GuiaClinicaId == guiaClinicaId.Value);

            if (!string.IsNullOrWhiteSpace(dificultad))
                query = query.Where(c => c.Dificultad.ToLower() == dificultad.ToLower());

            if (!string.IsNullOrWhiteSpace(busqueda))
                query = query.Where(c =>
                    EF.Functions.ILike(c.Titulo, $"%{busqueda}%") ||
                    EF.Functions.ILike(c.Premisa, $"%{busqueda}%"));

            var casos = await query
                .OrderByDescending(c => c.FechaCreacion)
                .Select(c => new CasoClinicoResumenDto
                {
                    Id = c.Id,
                    Titulo = c.Titulo,
                    Enfoque = c.Enfoque,
                    Dificultad = c.Dificultad,
                    Activo = c.Activo,
                    FechaCreacion = c.FechaCreacion,
                    CategoriaNombre = c.Categoria.Nombre,
                    TieneImagen = c.ImagenDatos != null && c.ImagenDatos.Length > 0,
                    TotalRespuestas = c.Respuestas.Count,
                    GuiaClinicaId = c.GuiaClinicaId,
                    GuiaClinicaTitulo = c.GuiaClinica != null ? c.GuiaClinica.Titulo : null
                })
                .ToListAsync();

            return Ok(casos);
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/CasosClinicos/5/admin
        // Vista completa para el panel Admin (incluye EsCorrecta, Justificacion).
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("{id}/admin")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CasoClinicoAdminDto>> GetCasoAdmin(int id)
        {
            var caso = await _context.CasosClinicos
                .Include(c => c.Categoria)
                .Include(c => c.CreadoPor)
                .Include(c => c.Opciones)
                .Include(c => c.GuiaClinica)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (caso == null)
                return NotFound(new { mensaje = "Caso clínico no encontrado." });

            return Ok(new CasoClinicoAdminDto
            {
                Id = caso.Id,
                CategoriaId = caso.CategoriaId,
                CategoriaNombre = caso.Categoria.Nombre,
                GuiaClinicaId = caso.GuiaClinicaId,
                GuiaClinicaTitulo = caso.GuiaClinica?.Titulo,
                Titulo = caso.Titulo,
                Enfoque = caso.Enfoque,
                Premisa = caso.Premisa,
                Pregunta = caso.Pregunta,
                ImagenBase64 = BytesToBase64(caso.ImagenDatos, caso.ImagenTipo),
                ImagenTipo = caso.ImagenTipo,
                Dificultad = caso.Dificultad,
                Activo = caso.Activo,
                FechaCreacion = caso.FechaCreacion,
                CreadoPorNombre = caso.CreadoPor.Nombre ?? caso.CreadoPor.Email,
                Opciones = caso.Opciones.OrderBy(o => o.Letra).Select(o => new OpcionRespuestaDto
                {
                    Id = o.Id,
                    Letra = o.Letra,
                    Texto = o.Texto,
                    EsCorrecta = o.EsCorrecta,
                    Justificacion = o.Justificacion
                }).ToList()
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/CasosClinicos/5
        // Vista para el usuario — sin revelar la respuesta correcta.
        // ?reintento=true → omite el bloqueo si el cooldown de 1 hora ya pasó.
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<CasoClinicoUsuarioDto>> GetCaso(
            int id,
            [FromQuery] bool reintento = false)
        {
            var caso = await _context.CasosClinicos
                .Include(c => c.Categoria)
                .Include(c => c.Opciones)
                .Include(c => c.GuiaClinica)
                .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

            if (caso == null)
                return NotFound(new { mensaje = "Caso clínico no encontrado." });

            int usuarioId = ObtenerUsuarioId();

            if (!User.IsInRole("Admin"))
            {
                var respuestaExistente = await _context.RespuestasUsuario
                    .FirstOrDefaultAsync(r => r.CasoId == id && r.UsuarioId == usuarioId);

                if (respuestaExistente != null)
                {
                    if (!reintento)
                        // Primera visita post-respuesta: informar que ya respondió
                        return Conflict(new { mensaje = "Ya respondiste este caso clínico.", yaRespondio = true });

                    // Modo reintento: verificar que haya pasado al menos 1 hora
                    var tiempoPasado = DateTime.Now - respuestaExistente.FechaRespuesta;
                    if (tiempoPasado < TimeSpan.FromHours(1))
                    {
                        var minutosRestantes = (int)Math.Ceiling(
                            (TimeSpan.FromHours(1) - tiempoPasado).TotalMinutes);
                        return StatusCode(429, new
                        {
                            mensaje = $"Debes esperar {minutosRestantes} minuto(s) más antes de reintentar.",
                            minutosRestantes,
                            disponibleEn = respuestaExistente.FechaRespuesta.AddHours(1)
                        });
                    }
                    // Cooldown superado → devolver caso normalmente
                }
            }

            return Ok(new CasoClinicoUsuarioDto
            {
                Id = caso.Id,
                CategoriaNombre = caso.Categoria.Nombre,
                GuiaClinicaId = caso.GuiaClinicaId,
                GuiaClinicaTitulo = caso.GuiaClinica?.Titulo,
                Titulo = caso.Titulo,
                Enfoque = caso.Enfoque,
                Premisa = caso.Premisa,
                Pregunta = caso.Pregunta,
                ImagenBase64 = BytesToBase64(caso.ImagenDatos, caso.ImagenTipo),
                ImagenTipo = caso.ImagenTipo,
                Dificultad = caso.Dificultad,
                Opciones = caso.Opciones.OrderBy(o => o.Letra).Select(o => new OpcionRespuestaPublicaDto
                {
                    Id = o.Id,
                    Letra = o.Letra,
                    Texto = o.Texto
                }).ToList()
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/CasosClinicos/5/imagen
        // Devuelve la imagen cruda como archivo — útil si se prefiere <img src="...">
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("{id}/imagen")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<IActionResult> GetImagen(int id)
        {
            var puedeVerInactivos = User.IsInRole("Admin");
            var caso = await _context.CasosClinicos
                .Select(c => new { c.Id, c.Activo, c.ImagenDatos, c.ImagenTipo })
                .FirstOrDefaultAsync(c => c.Id == id && (puedeVerInactivos || c.Activo));

            if (caso == null || caso.ImagenDatos == null || caso.ImagenDatos.Length == 0)
                return NotFound(new { mensaje = "Este caso no tiene imagen." });

            return File(caso.ImagenDatos, caso.ImagenTipo ?? "image/jpeg");
        }

        // ─────────────────────────────────────────────────────────────────────
        // POST: api/CasosClinicos
        // Crea un caso clínico completo con sus opciones de respuesta.
        // ─────────────────────────────────────────────────────────────────────
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CasoClinicoAdminDto>> PostCaso(CasoClinicoCreateDto dto)
        {
            // Validaciones de negocio
            if (dto.Opciones.Count < 2 || dto.Opciones.Count > 4)
                return BadRequest(new { mensaje = "El caso debe tener entre 2 y 4 opciones de respuesta." });

            int correctas = dto.Opciones.Count(o => o.EsCorrecta);
            if (correctas != 1)
                return BadRequest(new { mensaje = "Debe marcarse exactamente una opción como correcta." });

            var opcionCorrecta = dto.Opciones.First(o => o.EsCorrecta);
            if (string.IsNullOrWhiteSpace(opcionCorrecta.Justificacion))
                return BadRequest(new { mensaje = "La opción correcta debe incluir una justificación." });

            bool categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == dto.CategoriaId && c.Activa);
            if (!categoriaExiste)
                return BadRequest(new { mensaje = "La categoría indicada no existe o está inactiva." });

            // Validar guía clínica si se proporcionó
            if (dto.GuiaClinicaId.HasValue)
            {
                bool guiaExiste = await _context.GuiasClinicas.AnyAsync(g => g.Id == dto.GuiaClinicaId.Value);
                if (!guiaExiste)
                    return BadRequest(new { mensaje = "La guía clínica indicada no existe." });
            }

            // Convertir imagen Base64 → byte[]
            byte[]? imagenDatos = null;
            string? imagenTipoSeguro = null;
            if (!TryProcesarImagenBase64(dto.ImagenBase64, dto.ImagenTipo, out imagenDatos, out imagenTipoSeguro, out var errorImagen))
                return BadRequest(new { mensaje = errorImagen });

            var caso = new CasosClinicos
            {
                CategoriaId = dto.CategoriaId,
                GuiaClinicaId = dto.GuiaClinicaId,
                CreadoPorId = ObtenerUsuarioId(),
                Titulo = dto.Titulo.Trim(),
                Enfoque = dto.Enfoque?.Trim(),
                Premisa = dto.Premisa.Trim(),
                Pregunta = dto.Pregunta.Trim(),
                ImagenDatos = imagenDatos,
                ImagenTipo = imagenDatos != null ? imagenTipoSeguro : null,
                Dificultad = dto.Dificultad,
                Activo = true,
                FechaCreacion = DateTime.Now,
                Opciones = dto.Opciones.Select(o => new OpcionesRespuesta
                {
                    Letra = o.Letra.ToUpper().Trim(),
                    Texto = o.Texto.Trim(),
                    EsCorrecta = o.EsCorrecta,
                    Justificacion = o.EsCorrecta ? o.Justificacion?.Trim() : null
                }).ToList()
            };

            _context.CasosClinicos.Add(caso);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCasoAdmin), new { id = caso.Id },
                new { mensaje = "Caso clínico creado exitosamente.", id = caso.Id });
        }

        // ─────────────────────────────────────────────────────────────────────
        // PUT: api/CasosClinicos/5
        // Actualiza el caso y reemplaza todas sus opciones.
        // ─────────────────────────────────────────────────────────────────────
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutCaso(int id, CasoClinicoUpdateDto dto)
        {
            var caso = await _context.CasosClinicos
                .Include(c => c.Opciones)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (caso == null)
                return NotFound(new { mensaje = "Caso clínico no encontrado." });

            if (dto.Opciones.Count < 2 || dto.Opciones.Count > 4)
                return BadRequest(new { mensaje = "El caso debe tener entre 2 y 4 opciones de respuesta." });

            int correctas = dto.Opciones.Count(o => o.EsCorrecta);
            if (correctas != 1)
                return BadRequest(new { mensaje = "Debe marcarse exactamente una opción como correcta." });

            var opcionCorrecta = dto.Opciones.First(o => o.EsCorrecta);
            if (string.IsNullOrWhiteSpace(opcionCorrecta.Justificacion))
                return BadRequest(new { mensaje = "La opción correcta debe incluir una justificación." });

            bool categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == dto.CategoriaId && c.Activa);
            if (!categoriaExiste)
                return BadRequest(new { mensaje = "La categoría indicada no existe o está inactiva." });

            if (dto.GuiaClinicaId.HasValue)
            {
                bool guiaExiste = await _context.GuiasClinicas.AnyAsync(g => g.Id == dto.GuiaClinicaId.Value);
                if (!guiaExiste)
                    return BadRequest(new { mensaje = "La guía clínica indicada no existe." });
            }

            // Imagen
            if (!string.IsNullOrWhiteSpace(dto.ImagenBase64))
            {
                if (!TryProcesarImagenBase64(dto.ImagenBase64, dto.ImagenTipo, out var imagenDatosActualizados, out var imagenTipoSeguro, out var errorImagen))
                    return BadRequest(new { mensaje = errorImagen });

                caso.ImagenDatos = imagenDatosActualizados;
                caso.ImagenTipo = imagenTipoSeguro;
            }

            caso.CategoriaId = dto.CategoriaId;
            caso.GuiaClinicaId = dto.GuiaClinicaId;
            caso.Titulo = dto.Titulo.Trim();
            caso.Enfoque = dto.Enfoque?.Trim();
            caso.Premisa = dto.Premisa.Trim();
            caso.Pregunta = dto.Pregunta.Trim();
            caso.Dificultad = dto.Dificultad;
            caso.Activo = dto.Activo;

            // ── ACTUALIZAR OPCIONES EN LUGAR DE BORRAR Y RECREAR ──────────────────
            // Las opciones se emparejan por Letra (A, B, C, D).
            // Así los IDs existentes se conservan y las FK de respuestas_usuario
            // siguen siendo válidas → no hay SqlException de constraint.

            var letrasDto = dto.Opciones.Select(o => o.Letra.ToUpper().Trim()).ToHashSet();
            var letrasActuales = caso.Opciones.Select(o => o.Letra).ToHashSet();

            // 1. Eliminar solo las opciones que ya no vienen en el DTO
            //    (y que no tengan respuestas de usuarios asociadas)
            var opcionesAEliminar = caso.Opciones
                .Where(o => !letrasDto.Contains(o.Letra))
                .ToList();

            foreach (var opcion in opcionesAEliminar)
            {
                bool tieneRespuestas = await _context.RespuestasUsuario
                    .AnyAsync(r => r.OpcionSeleccionadaId == opcion.Id);

                if (tieneRespuestas)
                    return BadRequest(new
                    {
                        mensaje = $"No se puede eliminar la opción '{opcion.Letra}' porque " +
                                  "usuarios ya la seleccionaron. Puedes cambiar su texto pero no quitarla."
                    });

                _context.OpcionesRespuesta.Remove(opcion);
            }

            // 2. Actualizar las opciones existentes / agregar las nuevas
            foreach (var dtoOpcion in dto.Opciones)
            {
                var letra = dtoOpcion.Letra.ToUpper().Trim();
                var existente = caso.Opciones.FirstOrDefault(o => o.Letra == letra);

                if (existente != null)
                {
                    // Actualizar en sitio — el Id no cambia
                    existente.Texto = dtoOpcion.Texto.Trim();
                    existente.EsCorrecta = dtoOpcion.EsCorrecta;
                    existente.Justificacion = dtoOpcion.EsCorrecta
                        ? dtoOpcion.Justificacion?.Trim()
                        : null;
                }
                else
                {
                    // Nueva opción que no existía antes
                    caso.Opciones.Add(new OpcionesRespuesta
                    {
                        CasoId = id,
                        Letra = letra,
                        Texto = dtoOpcion.Texto.Trim(),
                        EsCorrecta = dtoOpcion.EsCorrecta,
                        Justificacion = dtoOpcion.EsCorrecta ? dtoOpcion.Justificacion?.Trim() : null
                    });
                }
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ─────────────────────────────────────────────────────────────────────
        // PATCH: api/CasosClinicos/5/toggle-activo
        // Activa/desactiva un caso sin editar el resto.
        // ─────────────────────────────────────────────────────────────────────
        [HttpPatch("{id}/toggle-activo")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleActivo(int id)
        {
            var caso = await _context.CasosClinicos.FindAsync(id);
            if (caso == null)
                return NotFound(new { mensaje = "Caso clínico no encontrado." });

            caso.Activo = !caso.Activo;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = $"Caso {(caso.Activo ? "activado" : "desactivado")} correctamente.", activo = caso.Activo });
        }

        // ─────────────────────────────────────────────────────────────────────
        // DELETE: api/CasosClinicos/5
        // Eliminación física — solo si no tiene respuestas de usuarios.
        // ─────────────────────────────────────────────────────────────────────
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCaso(int id)
        {
            var caso = await _context.CasosClinicos
                .Include(c => c.Respuestas)
                .Include(c => c.Opciones)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (caso == null)
                return NotFound(new { mensaje = "Caso clínico no encontrado." });

            if (caso.Respuestas.Any())
            {
                // Tiene historial de respuestas → solo soft-delete
                caso.Activo = false;
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = "El caso fue desactivado porque ya tiene respuestas registradas." });
            }

            _context.OpcionesRespuesta.RemoveRange(caso.Opciones);
            _context.CasosClinicos.Remove(caso);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static bool TryProcesarImagenBase64(
            string? imagenBase64,
            string? imagenTipoDeclarado,
            out byte[]? imagenDatos,
            out string? imagenTipoSeguro,
            out string? error)
        {
            imagenDatos = null;
            imagenTipoSeguro = null;
            error = null;

            if (string.IsNullOrWhiteSpace(imagenBase64))
                return true;

            var contenido = imagenBase64.Trim();
            string? tipoDataUri = null;

            if (contenido.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                var separador = contenido.IndexOf(',');
                if (separador <= 5)
                {
                    error = "La imagen proporcionada no es un Base64 válido.";
                    return false;
                }

                var encabezado = contenido[..separador];
                contenido = contenido[(separador + 1)..];

                var inicioMime = "data:".Length;
                var finMime = encabezado.IndexOf(';');
                if (finMime > inicioMime)
                    tipoDataUri = encabezado[inicioMime..finMime].Trim();
            }

            try
            {
                imagenDatos = Convert.FromBase64String(contenido);
            }
            catch
            {
                error = "La imagen proporcionada no es un Base64 válido.";
                return false;
            }

            if (imagenDatos.Length == 0)
            {
                error = "La imagen no contiene datos.";
                return false;
            }

            if (imagenDatos.Length > MaxImageBytes)
            {
                error = "La imagen supera el tamaño máximo permitido de 5 MB.";
                return false;
            }

            var tipoDetectado = DetectarMimeType(imagenDatos);
            if (tipoDetectado == null || !AllowedImageMimeTypes.Contains(tipoDetectado))
            {
                error = "Solo se permiten imágenes JPEG, PNG o WEBP.";
                return false;
            }

            var tipoDeclaradoNormalizado = NormalizarMimeType(imagenTipoDeclarado);
            var tipoDataUriNormalizado = NormalizarMimeType(tipoDataUri);

            if (!string.IsNullOrWhiteSpace(tipoDeclaradoNormalizado) &&
                !AllowedImageMimeTypes.Contains(tipoDeclaradoNormalizado))
            {
                error = "Solo se permiten imágenes JPEG, PNG o WEBP.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(tipoDeclaradoNormalizado) &&
                !string.Equals(tipoDeclaradoNormalizado, tipoDetectado, StringComparison.OrdinalIgnoreCase))
            {
                error = "El tipo de la imagen no coincide con el contenido enviado.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(tipoDataUriNormalizado) &&
                !string.Equals(tipoDataUriNormalizado, tipoDetectado, StringComparison.OrdinalIgnoreCase))
            {
                error = "El tipo de la imagen no coincide con el contenido enviado.";
                return false;
            }

            imagenTipoSeguro = tipoDetectado;
            return true;
        }

        private static string? DetectarMimeType(byte[] datos)
        {
            if (datos.Length >= 3 &&
                datos[0] == 0xFF &&
                datos[1] == 0xD8 &&
                datos[2] == 0xFF)
            {
                return "image/jpeg";
            }

            if (datos.Length >= 8 &&
                datos[0] == 0x89 &&
                datos[1] == 0x50 &&
                datos[2] == 0x4E &&
                datos[3] == 0x47 &&
                datos[4] == 0x0D &&
                datos[5] == 0x0A &&
                datos[6] == 0x1A &&
                datos[7] == 0x0A)
            {
                return "image/png";
            }

            if (datos.Length >= 12 &&
                datos[0] == 0x52 &&
                datos[1] == 0x49 &&
                datos[2] == 0x46 &&
                datos[3] == 0x46 &&
                datos[8] == 0x57 &&
                datos[9] == 0x45 &&
                datos[10] == 0x42 &&
                datos[11] == 0x50)
            {
                return "image/webp";
            }

            return null;
        }

        private static string? NormalizarMimeType(string? mimeType)
        {
            return string.IsNullOrWhiteSpace(mimeType)
                ? null
                : mimeType.Trim().ToLowerInvariant();
        }
    }
}
