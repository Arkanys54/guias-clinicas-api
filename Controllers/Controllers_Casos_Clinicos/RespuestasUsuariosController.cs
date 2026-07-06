using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.Models;
using GuiasClinicasAPI.DTOs.Casos_Clinicoas_DTOs;

namespace GuiasClinicasAPI.Controllers.Controllers_Casos_Clinicos
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RespuestasUsuarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Tiempo mínimo que debe transcurrir antes de permitir un reintento
        private static readonly TimeSpan TiempoEspera = TimeSpan.FromHours(1);

        public RespuestasUsuarioController(AppDbContext context)
        {
            _context = context;
        }

        private int ObtenerUsuarioId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // ─────────────────────────────────────────────────────────────────────
        // POST: api/RespuestasUsuario
        // El usuario responde un caso clínico por primera vez.
        // Devuelve feedback inmediato con la respuesta correcta y justificación.
        // ─────────────────────────────────────────────────────────────────────
        [HttpPost]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<RespuestaResultadoDto>> Responder(RespuestaUsuarioCreateDto dto)
        {
            int usuarioId = ObtenerUsuarioId();

            var caso = await _context.CasosClinicos
                .Include(c => c.Opciones)
                .FirstOrDefaultAsync(c => c.Id == dto.CasoId && c.Activo);

            if (caso == null)
                return NotFound(new { mensaje = "Caso clínico no encontrado o inactivo." });

            // Un usuario solo puede responder cada caso una vez (usar PUT para reintentar)
            bool yaRespondio = await _context.RespuestasUsuario
                .AnyAsync(r => r.CasoId == dto.CasoId && r.UsuarioId == usuarioId);

            if (yaRespondio)
                return Conflict(new
                {
                    mensaje = "Ya respondiste este caso. Puedes actualizarla con PUT /api/RespuestasUsuario/{casoId} si ha pasado al menos 1 hora.",
                    yaRespondido = true
                });

            var opcionSeleccionada = caso.Opciones.FirstOrDefault(o => o.Id == dto.OpcionSeleccionadaId);
            if (opcionSeleccionada == null)
                return BadRequest(new { mensaje = "La opción seleccionada no pertenece a este caso." });

            var opcionCorrecta = caso.Opciones.First(o => o.EsCorrecta);

            var respuesta = new RespuestasUsuario
            {
                UsuarioId = usuarioId,
                CasoId = dto.CasoId,
                OpcionSeleccionadaId = dto.OpcionSeleccionadaId,
                EsCorrecta = opcionSeleccionada.EsCorrecta,
                FechaRespuesta = DateTime.Now
            };

            _context.RespuestasUsuario.Add(respuesta);
            await _context.SaveChangesAsync();

            return Ok(ConstruirResultado(respuesta.Id, opcionSeleccionada, opcionCorrecta, caso.Opciones));
        }

        // ─────────────────────────────────────────────────────────────────────
        // PUT: api/RespuestasUsuario/{casoId}
        // Permite al usuario cambiar su respuesta a un caso ya respondido,
        // siempre que haya transcurrido al menos 1 hora desde la última respuesta.
        // ─────────────────────────────────────────────────────────────────────
        [HttpPut("{casoId}")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<RespuestaResultadoDto>> ActualizarRespuesta(
            int casoId,
            [FromBody] ActualizarRespuestaDto dto)
        {
            int usuarioId = ObtenerUsuarioId();

            // Buscar la respuesta existente
            var respuestaExistente = await _context.RespuestasUsuario
                .FirstOrDefaultAsync(r => r.CasoId == casoId && r.UsuarioId == usuarioId);

            if (respuestaExistente == null)
                return NotFound(new { mensaje = "No has respondido este caso aún. Usa POST para responderlo por primera vez." });

            // Verificar que ha pasado al menos 1 hora
            var tiempoPasado = DateTime.Now - respuestaExistente.FechaRespuesta;
            if (tiempoPasado < TiempoEspera)
            {
                var minutosRestantes = (int)Math.Ceiling((TiempoEspera - tiempoPasado).TotalMinutes);
                return StatusCode(429, new
                {
                    mensaje = $"Debes esperar {minutosRestantes} minuto(s) más antes de cambiar tu respuesta.",
                    minutosRestantes,
                    disponibleEn = respuestaExistente.FechaRespuesta.Add(TiempoEspera)
                });
            }

            // Cargar el caso con opciones
            var caso = await _context.CasosClinicos
                .Include(c => c.Opciones)
                .FirstOrDefaultAsync(c => c.Id == casoId && c.Activo);

            if (caso == null)
                return NotFound(new { mensaje = "Caso clínico no encontrado o inactivo." });

            var nuevaOpcion = caso.Opciones.FirstOrDefault(o => o.Id == dto.OpcionSeleccionadaId);
            if (nuevaOpcion == null)
                return BadRequest(new { mensaje = "La opción seleccionada no pertenece a este caso." });

            var opcionCorrecta = caso.Opciones.First(o => o.EsCorrecta);

            // Actualizar la respuesta
            respuestaExistente.OpcionSeleccionadaId = dto.OpcionSeleccionadaId;
            respuestaExistente.EsCorrecta = nuevaOpcion.EsCorrecta;
            respuestaExistente.FechaRespuesta = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(ConstruirResultado(respuestaExistente.Id, nuevaOpcion, opcionCorrecta, caso.Opciones));
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/RespuestasUsuario/mis-respuestas
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("mis-respuestas")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<IEnumerable<RespuestaUsuarioDto>>> GetMisRespuestas()
        {
            int usuarioId = ObtenerUsuarioId();

            var respuestas = await _context.RespuestasUsuario
                .Where(r => r.UsuarioId == usuarioId)
                .Include(r => r.Caso).ThenInclude(c => c.Categoria)
                .Include(r => r.OpcionSeleccionada)
                .OrderByDescending(r => r.FechaRespuesta)
                .Select(r => new RespuestaUsuarioDto
                {
                    Id = r.Id,
                    CasoId = r.CasoId,
                    CasoTitulo = r.Caso.Titulo,
                    CategoriaNombre = r.Caso.Categoria.Nombre,
                    LetraSeleccionada = r.OpcionSeleccionada.Letra,
                    EsCorrecta = r.EsCorrecta,
                    FechaRespuesta = r.FechaRespuesta
                })
                .ToListAsync();

            return Ok(respuestas);
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/RespuestasUsuario/mis-estadisticas
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("mis-estadisticas")]
        [Authorize(Roles = "Admin,Empresa,Usuario")]
        public async Task<ActionResult<EstadisticasUsuarioDto>> GetMisEstadisticas()
        {
            int usuarioId = ObtenerUsuarioId();

            var respuestas = await _context.RespuestasUsuario
                .Where(r => r.UsuarioId == usuarioId)
                .Include(r => r.Caso).ThenInclude(c => c.Categoria)
                .ToListAsync();

            int total = respuestas.Count;
            int correctas = respuestas.Count(r => r.EsCorrecta);

            var porCategoria = respuestas
                .GroupBy(r => r.Caso.Categoria.Nombre)
                .Select(g => new EstadisticasPorCategoriaDto
                {
                    CategoriaNombre = g.Key,
                    Respondidos = g.Count(),
                    Correctos = g.Count(r => r.EsCorrecta),
                    Porcentaje = g.Count() > 0
                        ? Math.Round((double)g.Count(r => r.EsCorrecta) / g.Count() * 100, 1)
                        : 0
                })
                .OrderByDescending(c => c.Respondidos)
                .ToList();

            return Ok(new EstadisticasUsuarioDto
            {
                TotalRespondidos = total,
                TotalCorrectos = correctas,
                TotalIncorrectos = total - correctas,
                PorcentajeAcierto = total > 0
                    ? Math.Round((double)correctas / total * 100, 1)
                    : 0,
                PorCategoria = porCategoria
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/RespuestasUsuario/usuario/{usuarioId}   [Admin]
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("usuario/{usuarioId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<RespuestaUsuarioDto>>> GetRespuestasDeUsuario(int usuarioId)
        {
            bool usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == usuarioId);
            if (!usuarioExiste)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            var respuestas = await _context.RespuestasUsuario
                .Where(r => r.UsuarioId == usuarioId)
                .Include(r => r.Caso).ThenInclude(c => c.Categoria)
                .Include(r => r.OpcionSeleccionada)
                .OrderByDescending(r => r.FechaRespuesta)
                .Select(r => new RespuestaUsuarioDto
                {
                    Id = r.Id,
                    CasoId = r.CasoId,
                    CasoTitulo = r.Caso.Titulo,
                    CategoriaNombre = r.Caso.Categoria.Nombre,
                    LetraSeleccionada = r.OpcionSeleccionada.Letra,
                    EsCorrecta = r.EsCorrecta,
                    FechaRespuesta = r.FechaRespuesta
                })
                .ToListAsync();

            return Ok(respuestas);
        }

        // ─────────────────────────────────────────────────────────────────────
        // GET: api/RespuestasUsuario/caso/{casoId}/estadisticas   [Admin]
        // ─────────────────────────────────────────────────────────────────────
        [HttpGet("caso/{casoId}/estadisticas")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> GetEstadisticasCaso(int casoId)
        {
            bool casoExiste = await _context.CasosClinicos.AnyAsync(c => c.Id == casoId);
            if (!casoExiste)
                return NotFound(new { mensaje = "Caso clínico no encontrado." });

            var respuestas = await _context.RespuestasUsuario
                .Where(r => r.CasoId == casoId)
                .Include(r => r.OpcionSeleccionada)
                .ToListAsync();

            int total = respuestas.Count;
            int correctas = respuestas.Count(r => r.EsCorrecta);

            var distribucion = respuestas
                .GroupBy(r => r.OpcionSeleccionada.Letra)
                .Select(g => new
                {
                    Letra = g.Key,
                    Selecciones = g.Count(),
                    Porcentaje = total > 0
                        ? Math.Round((double)g.Count() / total * 100, 1)
                        : 0
                })
                .OrderBy(g => g.Letra)
                .ToList();

            return Ok(new
            {
                CasoId = casoId,
                TotalRespuestas = total,
                TotalCorrectas = correctas,
                PorcentajeAcierto = total > 0
                    ? Math.Round((double)correctas / total * 100, 1)
                    : 0,
                DistribucionOpciones = distribucion
            });
        }

        // ─────────────────────────────────────────────────────────────────────
        // Helper: construye el DTO de resultado reutilizable
        // ─────────────────────────────────────────────────────────────────────
        private static RespuestaResultadoDto ConstruirResultado(
            int respuestaId,
            OpcionesRespuesta opcionSeleccionada,
            OpcionesRespuesta opcionCorrecta,
            IEnumerable<OpcionesRespuesta> todasLasOpciones)
        {
            return new RespuestaResultadoDto
            {
                RespuestaId = respuestaId,
                EsCorrecta = opcionSeleccionada.EsCorrecta,
                LetraSeleccionada = opcionSeleccionada.Letra,
                LetraCorrecta = opcionCorrecta.Letra,
                Justificacion = opcionCorrecta.Justificacion ?? string.Empty,
                Opciones = todasLasOpciones
                    .OrderBy(o => o.Letra)
                    .Select(o => new OpcionRespuestaResultadoDto
                    {
                        Id = o.Id,
                        Letra = o.Letra,
                        Texto = o.Texto,
                        EsCorrecta = o.EsCorrecta,
                        Justificacion = o.EsCorrecta ? o.Justificacion : null
                    }).ToList()
            };
        }
    }
}