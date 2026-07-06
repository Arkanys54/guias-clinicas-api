using System.Security.Claims;
using System.Text.Json;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs.AlgoritmosClinicos;
using GuiasClinicasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AlgoritmosPersistenciaController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAlgoritmoJsonService _jsonService;
        private readonly IAlgoritmoPersistenciaService _persistenciaService;

        public AlgoritmosPersistenciaController(AppDbContext context)
        {
            _context = context;
            _jsonService = new AlgoritmoJsonService();
            _persistenciaService = new AlgoritmoPersistenciaService(
                context,
                _jsonService,
                new ValidadorDefinicionAlgoritmoService());
        }

        [HttpGet("resumen")]
        [ProducesResponseType(typeof(IEnumerable<ResumenAlgoritmoEditorDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ResumenAlgoritmoEditorDto>>> ObtenerResumen()
        {
            var algoritmos = await _context.Algoritmos
                .AsNoTracking()
                .Include(a => a.Categoria)
                .Include(a => a.Versiones)
                .OrderBy(a => a.Nombre)
                .ToListAsync();

            var resultado = algoritmos.Select(a =>
            {
                var metadata = LeerJsonSeguro<ResumenAlgoritmoMetadataInterno>(a.Descripcion);

                return new ResumenAlgoritmoEditorDto
                {
                    Id = a.Id,
                    Clave = string.IsNullOrWhiteSpace(metadata?.Clave) ? a.Nombre.ToLowerInvariant().Replace(" ", "-") : metadata.Clave,
                    Nombre = a.Nombre,
                    Descripcion = metadata?.Descripcion,
                    CategoriaNombre = a.Categoria?.Nombre,
                    CategoriaClave = string.IsNullOrWhiteSpace(metadata?.CategoriaClave) ? a.Categoria?.Nombre : metadata.CategoriaClave,
                    Activo = a.Activo,
                    TotalVersiones = a.Versiones.Count,
                    Versiones = a.Versiones
                        .OrderByDescending(v => v.NumeroVersion)
                        .Select(v =>
                        {
                            var metadataVersion = LeerJsonSeguro<ResumenVersionMetadataInterno>(v.NotasCambio);
                            return new ResumenVersionAlgoritmoEditorDto
                            {
                                Id = v.Id,
                                NumeroVersion = v.NumeroVersion,
                                VersionClave = string.IsNullOrWhiteSpace(metadataVersion?.VersionClave)
                                    ? $"v{v.NumeroVersion}"
                                    : metadataVersion.VersionClave,
                                Estado = v.Estado,
                                FechaCreacion = v.FechaCreacion,
                                FechaEstado = v.FechaEstado,
                                ValidacionCompleta = v.ValidacionCompleta
                            };
                        })
                        .ToList()
                };
            });

            return Ok(resultado);
        }

        [HttpPost("guardar-json")]
        [ProducesResponseType(typeof(ResultadoPersistenciaAlgoritmoDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResultadoPersistenciaAlgoritmoDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ResultadoPersistenciaAlgoritmoDto), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ResultadoPersistenciaAlgoritmoDto), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ResultadoPersistenciaAlgoritmoDto>> GuardarJsonEnBd(
            [FromBody] GuardarAlgoritmoJsonEnBdRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Json))
                return BadRequest(new { mensaje = "Debes enviar el JSON del algoritmo." });

            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var resultado = await _persistenciaService.GuardarDesdeJsonAsync(
                request.Json,
                usuarioId.Value,
                request.SobrescribirVersionExistente,
                request.CategoriaId);

            return CrearRespuestaPersistencia(resultado);
        }

        [HttpPost("guardar-definicion")]
        [ProducesResponseType(typeof(ResultadoPersistenciaAlgoritmoDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResultadoPersistenciaAlgoritmoDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ResultadoPersistenciaAlgoritmoDto), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ResultadoPersistenciaAlgoritmoDto), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ResultadoPersistenciaAlgoritmoDto>> GuardarDefinicionEnBd(
            [FromBody] GuardarDefinicionAlgoritmoEnBdRequestDto request)
        {
            if (request?.Definicion == null)
                return BadRequest(new { mensaje = "Debes enviar la definición del algoritmo." });

            var usuarioId = ObtenerUsuarioId();
            if (!usuarioId.HasValue)
                return Unauthorized(new { mensaje = "Token inválido o expirado." });

            var resultado = await _persistenciaService.GuardarDefinicionAsync(
                request.Definicion,
                usuarioId.Value,
                request.SobrescribirVersionExistente,
                request.CategoriaId);

            return CrearRespuestaPersistencia(resultado);
        }

        [HttpGet("versiones/{versionId:int}")]
        [ProducesResponseType(typeof(DefinicionAlgoritmoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DefinicionAlgoritmoDto>> ObtenerDefinicionDesdeVersion(int versionId)
        {
            var definicion = await _persistenciaService.ReconstruirVersionAsync(versionId);
            if (definicion == null)
                return NotFound(new { mensaje = "No se encontró esa versión de algoritmo." });

            return Ok(definicion);
        }

        [HttpGet("versiones/{versionId:int}/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerJsonDesdeVersion(int versionId)
        {
            var definicion = await _persistenciaService.ReconstruirVersionAsync(versionId);
            if (definicion == null)
                return NotFound(new { mensaje = "No se encontró esa versión de algoritmo." });

            return Content(_jsonService.Serializar(definicion), "application/json");
        }

        [HttpGet("algoritmos/{algoritmoId:int}/versiones/{numeroVersion:int}")]
        [ProducesResponseType(typeof(DefinicionAlgoritmoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DefinicionAlgoritmoDto>> ObtenerDefinicionDesdeNumeroVersion(
            int algoritmoId,
            int numeroVersion)
        {
            var definicion = await _persistenciaService.ReconstruirVersionAsync(algoritmoId, numeroVersion);
            if (definicion == null)
                return NotFound(new { mensaje = "No se encontró esa versión del algoritmo." });

            return Ok(definicion);
        }

        [HttpGet("algoritmos/{algoritmoId:int}/versiones/{numeroVersion:int}/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerJsonDesdeNumeroVersion(int algoritmoId, int numeroVersion)
        {
            var definicion = await _persistenciaService.ReconstruirVersionAsync(algoritmoId, numeroVersion);
            if (definicion == null)
                return NotFound(new { mensaje = "No se encontró esa versión del algoritmo." });

            return Content(_jsonService.Serializar(definicion), "application/json");
        }

        [HttpGet("algoritmos/{algoritmoId:int}/ultima-version")]
        [ProducesResponseType(typeof(DefinicionAlgoritmoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DefinicionAlgoritmoDto>> ObtenerUltimaVersion(int algoritmoId)
        {
            var definicion = await _persistenciaService.ReconstruirUltimaVersionAsync(algoritmoId);
            if (definicion == null)
                return NotFound(new { mensaje = "No se encontró ninguna versión para ese algoritmo." });

            return Ok(definicion);
        }

        [HttpGet("algoritmos/{algoritmoId:int}/ultima-version/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObtenerUltimaVersionJson(int algoritmoId)
        {
            var definicion = await _persistenciaService.ReconstruirUltimaVersionAsync(algoritmoId);
            if (definicion == null)
                return NotFound(new { mensaje = "No se encontró ninguna versión para ese algoritmo." });

            return Content(_jsonService.Serializar(definicion), "application/json");
        }

        [HttpPatch("algoritmos/{algoritmoId:int}/activo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ActualizarActivoAlgoritmo(
            int algoritmoId,
            [FromBody] ActualizarActivoAlgoritmoRequestDto request)
        {
            if (request == null)
                return BadRequest(new { mensaje = "Debes indicar la visibilidad deseada del algoritmo." });

            var algoritmo = await _context.Algoritmos
                .FirstOrDefaultAsync(a => a.Id == algoritmoId);

            if (algoritmo == null)
                return NotFound(new { mensaje = "No se encontró el algoritmo solicitado." });

            if (algoritmo.Activo == request.Activo)
            {
                return Ok(new
                {
                    mensaje = request.Activo
                        ? "El algoritmo ya estaba visible."
                        : "El algoritmo ya estaba oculto.",
                    activo = algoritmo.Activo
                });
            }

            algoritmo.Activo = request.Activo;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = request.Activo
                    ? "El algoritmo ahora está visible."
                    : "El algoritmo fue ocultado del listado activo.",
                activo = algoritmo.Activo
            });
        }

        [HttpDelete("algoritmos/{algoritmoId:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> EliminarAlgoritmo(int algoritmoId)
        {
            var algoritmo = await _context.Algoritmos
                .FirstOrDefaultAsync(a => a.Id == algoritmoId);

            if (algoritmo == null)
                return NotFound(new { mensaje = "No se encontró el algoritmo solicitado." });

            var tieneSesiones = await _context.SesionesAlgoritmo
                .AsNoTracking()
                .AnyAsync(s => s.AlgoritmoId == algoritmoId);

            if (tieneSesiones)
            {
                return Conflict(new
                {
                    mensaje = "No se puede eliminar el algoritmo porque ya tiene sesiones registradas. Puedes ocultarlo en su lugar."
                });
            }

            _context.Algoritmos.Remove(algoritmo);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "El algoritmo se eliminó correctamente." });
        }

        private ActionResult<ResultadoPersistenciaAlgoritmoDto> CrearRespuestaPersistencia(
            ResultadoPersistenciaAlgoritmoDto resultado)
        {
            if (resultado.Exito)
            {
                return CreatedAtAction(
                    nameof(ObtenerDefinicionDesdeVersion),
                    new { versionId = resultado.VersionId },
                    resultado);
            }

            return resultado.Codigo switch
            {
                "usuario_invalido" => Unauthorized(resultado),
                "version_duplicada" => Conflict(resultado),
                "version_con_sesiones" => Conflict(resultado),
                _ => BadRequest(resultado)
            };
        }

        private int? ObtenerUsuarioId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (claim == null || !int.TryParse(claim.Value, out var usuarioId))
                return null;

            return usuarioId;
        }

        private static T? LeerJsonSeguro<T>(string? json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch
            {
                return null;
            }
        }

        private class ResumenAlgoritmoMetadataInterno
        {
            public string Clave { get; set; }
            public string Descripcion { get; set; }
            public string CategoriaClave { get; set; }
        }

        private class ResumenVersionMetadataInterno
        {
            public string VersionClave { get; set; }
        }
    }
}
