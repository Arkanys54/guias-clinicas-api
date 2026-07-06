using GuiasClinicasAPI.DTOs.AlgoritmosClinicos;
using GuiasClinicasAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GuiasClinicasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AlgoritmosJsonController : ControllerBase
    {
        private readonly IAlgoritmoJsonService _algoritmoJsonService;
        private readonly IValidadorDefinicionAlgoritmoService _validadorDefinicion;

        public AlgoritmosJsonController()
        {
            _algoritmoJsonService = new AlgoritmoJsonService();
            _validadorDefinicion = new ValidadorDefinicionAlgoritmoService();
        }

        [HttpPost("validar")]
        [ProducesResponseType(typeof(ResultadoValidacionDefinicionAlgoritmoDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ResultadoValidacionDefinicionAlgoritmoDto> ValidarDefinicion(
            [FromBody] DefinicionAlgoritmoDto definicion)
        {
            if (definicion == null)
                return BadRequest(new { mensaje = "La definición del algoritmo es obligatoria." });

            var resultado = _validadorDefinicion.Validar(definicion);
            return Ok(resultado);
        }

        [HttpPost("validar-json")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult ValidarJson([FromBody] ValidarAlgoritmoJsonRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Json))
                return BadRequest(new { mensaje = "Debes enviar el JSON del algoritmo." });

            try
            {
                var definicion = _algoritmoJsonService.Deserializar(request.Json);
                var validacion = _validadorDefinicion.Validar(definicion);

                return Ok(new
                {
                    definicion,
                    validacion
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    mensaje = "No fue posible interpretar el JSON del algoritmo.",
                    detalle = ex.Message
                });
            }
        }

        [HttpGet("ejemplos/vvc")]
        [ProducesResponseType(typeof(DefinicionAlgoritmoDto), StatusCodes.Status200OK)]
        public ActionResult<DefinicionAlgoritmoDto> ObtenerEjemploVvc()
        {
            return Ok(AlgoritmosClinicosEjemplos.CrearVvc());
        }

        [HttpGet("ejemplos/vvc/json")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult ObtenerEjemploVvcJson()
        {
            var definicion = AlgoritmosClinicosEjemplos.CrearVvc();
            var json = _algoritmoJsonService.Serializar(definicion);
            return Content(json, "application/json");
        }
    }
}
