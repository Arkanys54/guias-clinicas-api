using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GuiasClinicasAPI.Services;
using GuiasClinicasAPI.DTOs;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]   // Cualquier usuario autenticado puede buscar
    public class BuscadorController : ControllerBase
    {
        private readonly IBuscadorService _buscadorService;

        public BuscadorController(IBuscadorService buscadorService)
        {
            _buscadorService = buscadorService;
        }

        /// <summary>
        /// Busca UN SOLO hallazgo (el más relevante)
        /// </summary>
        [HttpGet("buscar")]
        [ProducesResponseType(typeof(BusquedaResultadoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<BusquedaResultadoDto>> BuscarHallazgo(
            [FromQuery(Name = "termino")] string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return BadRequest(new
                {
                    error = "El término de búsqueda no puede estar vacío.",
                    message = "Proporcione un término de búsqueda válido."
                });
            }

            try
            {
                var resultado = await _buscadorService.BuscarHallazgoYRecomendacionesAsync(termino);
                if (resultado == null)
                    return NoContent();

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Error durante la búsqueda.",
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Busca MÚLTIPLES hallazgos (respeta el parámetro limite)
        /// </summary>
        [HttpGet("buscar-multiples")]
        [ProducesResponseType(typeof(List<BusquedaResultadoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<BusquedaResultadoDto>>> BuscarMultiples(
            [FromQuery] string termino,
            [FromQuery] int limite = 5)
        {
            if (string.IsNullOrWhiteSpace(termino))
            {
                return BadRequest(new
                {
                    error = "El término de búsqueda no puede estar vacío.",
                    message = "Proporcione un término de búsqueda válido."
                });
            }

            if (limite < 1 || limite > 50)
            {
                return BadRequest(new
                {
                    error = "El límite debe estar entre 1 y 50.",
                    message = $"Límite proporcionado: {limite}"
                });
            }

            try
            {
                var resultados = await _buscadorService.BuscarMultiplesHallazgosAsync(termino, limite);
                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Error durante la búsqueda múltiple.",
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Sugerencias en tiempo real mientras el usuario escribe (autocomplete)
        /// Uso: GET /api/buscador/sugerencias?termino=cvv&limite=10
        /// </summary>
        [HttpGet("sugerencias")]
        [ProducesResponseType(typeof(List<SugerenciaHallazgoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<SugerenciaHallazgoDto>>> ObtenerSugerencias(
            [FromQuery(Name = "termino")] string termino,
            [FromQuery] int limite = 10)
        {
            if (string.IsNullOrWhiteSpace(termino) || termino.Length < 2)
                return Ok(new List<SugerenciaHallazgoDto>());

            if (limite < 1 || limite > 50)
            {
                return BadRequest(new
                {
                    error = "El límite debe estar entre 1 y 50.",
                    message = $"Límite proporcionado: {limite}"
                });
            }

            try
            {
                var sugerencias = await _buscadorService.ObtenerSugerenciasAsync(termino, limite);
                return Ok(sugerencias);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    error = "Error al obtener sugerencias.",
                    message = ex.Message
                });
            }
        }
    }
}