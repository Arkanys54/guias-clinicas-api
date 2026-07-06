using System.Text.Json;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs.AlgoritmosClinicos;
using GuiasClinicasAPI.Models;
using GuiasClinicasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AlgoritmosClinicosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAlgoritmoPersistenciaService _persistenciaService;

        public AlgoritmosClinicosController(AppDbContext context)
        {
            _context = context;
            _persistenciaService = new AlgoritmoPersistenciaService(
                context,
                new AlgoritmoJsonService(),
                new ValidadorDefinicionAlgoritmoService());
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AlgoritmoCatalogoMovilDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<AlgoritmoCatalogoMovilDto>>> ObtenerCatalogo(
            [FromQuery] string? categoriaClave = null)
        {
            var algoritmos = await _context.Algoritmos
                .AsNoTracking()
                .Include(a => a.Categoria)
                .Include(a => a.Versiones)
                .Where(a => a.Activo)
                .OrderBy(a => a.Nombre)
                .ToListAsync();

            var resultado = algoritmos
                .Select(a => ConstruirResumenMovil(a))
                .Where(r => r != null)
                .Where(r =>
                    string.IsNullOrWhiteSpace(categoriaClave) ||
                    string.Equals(r.CategoriaClave, categoriaClave, StringComparison.OrdinalIgnoreCase))
                .OrderBy(r => r.Nombre)
                .ToList()!;

            return Ok(resultado);
        }

        [HttpGet("{algoritmoId:int}")]
        [ProducesResponseType(typeof(DefinicionAlgoritmoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DefinicionAlgoritmoDto>> ObtenerVersionPublicada(int algoritmoId)
        {
            var versionId = await _context.VersionesAlgoritmo
                .AsNoTracking()
                .Where(v =>
                    v.AlgoritmoId == algoritmoId &&
                    v.Algoritmo.Activo &&
                    v.Estado == EstadosDefinicionAlgoritmoMotor.Publicado)
                .OrderByDescending(v => v.NumeroVersion)
                .ThenByDescending(v => v.FechaEstado)
                .Select(v => v.Id)
                .FirstOrDefaultAsync();

            if (versionId == 0)
                return NotFound(new { mensaje = "No se encontró una versión publicada para ese algoritmo." });

            var definicion = await _persistenciaService.ReconstruirVersionAsync(versionId);
            if (definicion == null)
                return NotFound(new { mensaje = "No se pudo reconstruir la definición publicada del algoritmo." });

            return Ok(definicion);
        }

        private static AlgoritmoCatalogoMovilDto? ConstruirResumenMovil(Algoritmos algoritmo)
        {
            var versionPublicada = algoritmo.Versiones
                .Where(v => string.Equals(v.Estado, EstadosDefinicionAlgoritmoMotor.Publicado, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(v => v.NumeroVersion)
                .ThenByDescending(v => v.FechaEstado)
                .FirstOrDefault();

            if (versionPublicada == null)
                return null;

            var metadataAlgoritmo = LeerJsonSeguro<ResumenAlgoritmoMetadataInterno>(algoritmo.Descripcion);
            var metadataVersion = LeerJsonSeguro<ResumenVersionMetadataInterno>(versionPublicada.NotasCambio);

            return new AlgoritmoCatalogoMovilDto
            {
                Id = algoritmo.Id,
                VersionId = versionPublicada.Id,
                Clave = string.IsNullOrWhiteSpace(metadataAlgoritmo?.Clave)
                    ? algoritmo.Nombre.Trim().ToLowerInvariant().Replace(" ", "-")
                    : metadataAlgoritmo.Clave,
                Nombre = algoritmo.Nombre,
                Descripcion = metadataAlgoritmo?.Descripcion,
                CategoriaId = algoritmo.CategoriaId,
                CategoriaNombre = algoritmo.Categoria?.Nombre,
                CategoriaClave = string.IsNullOrWhiteSpace(metadataAlgoritmo?.CategoriaClave)
                    ? algoritmo.Categoria?.Nombre ?? string.Empty
                    : metadataAlgoritmo.CategoriaClave,
                VersionClave = string.IsNullOrWhiteSpace(metadataVersion?.VersionClave)
                    ? $"v{versionPublicada.NumeroVersion}"
                    : metadataVersion.VersionClave,
                NumeroVersion = versionPublicada.NumeroVersion,
                EvidenciaRef = string.IsNullOrWhiteSpace(metadataAlgoritmo?.EvidenciaRef)
                    ? algoritmo.EvidenciaRef
                    : metadataAlgoritmo.EvidenciaRef,
                Icono = algoritmo.Icono
            };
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
            public string EvidenciaRef { get; set; }
        }

        private class ResumenVersionMetadataInterno
        {
            public string VersionClave { get; set; }
        }
    }
}
