using System.Security.Claims;
using GuiasClinicasAPI.Context;
using GuiasClinicasAPI.DTOs.Assistant;
using GuiasClinicasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AssistantController : ControllerBase
    {
        private readonly IAssistantService _assistantService;

        public AssistantController(AppDbContext context, IBuscadorService buscadorService, IConfiguration configuration)
        {
            var geminiService = new GeminiLlmService(configuration);
            _assistantService = new AssistantService(
                context,
                buscadorService,
                new AlgoritmoPersistenciaService(
                    context,
                    new AlgoritmoJsonService(),
                    new ValidadorDefinicionAlgoritmoService()),
                geminiService);
        }

        [HttpPost("query")]
        [ProducesResponseType(typeof(AssistantResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AssistantResponseDto>> Query([FromBody] AssistantQueryRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Mensaje))
                return BadRequest(new { mensaje = "El mensaje es obligatorio." });

            var response = await _assistantService.ProcesarConsultaAsync(request, ObtenerUsuarioId());
            return Ok(response);
        }

        [HttpPost("classify-intent")]
        [ProducesResponseType(typeof(AssistantIntentResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AssistantIntentResultDto>> ClassifyIntent([FromBody] AssistantClassifyIntentRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Mensaje))
                return BadRequest(new { mensaje = "El mensaje es obligatorio." });

            var response = await _assistantService.ClasificarIntentAsync(request);
            return Ok(response);
        }

        [HttpPost("explain-node")]
        [ProducesResponseType(typeof(AssistantResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AssistantResponseDto>> ExplainNode([FromBody] AssistantExplainNodeRequestDto request)
        {
            if (request == null || request.AlgoritmoId <= 0 || string.IsNullOrWhiteSpace(request.NodoClave))
                return BadRequest(new { mensaje = "AlgoritmoId y NodoClave son obligatorios." });

            var response = await _assistantService.ExplicarNodoAsync(request, ObtenerUsuarioId());
            return Ok(response);
        }

        [HttpGet("suggestions")]
        [ProducesResponseType(typeof(List<AssistantSuggestionDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AssistantSuggestionDto>>> Suggestions(
            [FromQuery(Name = "texto")] string texto,
            [FromQuery] int limite = 8)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return Ok(new List<AssistantSuggestionDto>());

            var response = await _assistantService.ObtenerSugerenciasAsync(texto, limite);
            return Ok(response);
        }

        [HttpGet("provider-status")]
        [ProducesResponseType(typeof(AssistantProviderStatusDto), StatusCodes.Status200OK)]
        public ActionResult<AssistantProviderStatusDto> ProviderStatus()
        {
            return Ok(_assistantService.ObtenerEstadoProveedor());
        }

        private int? ObtenerUsuarioId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                ?? User.FindFirst("sub");

            return claim != null && int.TryParse(claim.Value, out var usuarioId)
                ? usuarioId
                : null;
        }
    }
}
