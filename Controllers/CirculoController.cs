using GeometrinaApiWeb.Logic;
using GeometrinaApiWeb.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeometrinaApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CirculoController : ControllerBase
    {
        private readonly Calculos2D _calculosLogic;

        public CirculoController(Calculos2D calculosLogic)
        {
            _calculosLogic = calculosLogic;
        }

        [HttpPost]
        [Route("AreaCirculoRadio")]
        public IActionResult AreaCirculoRadio([FromBody] CirculoDTOs objeto)
        {
            if(objeto.Dato <= 0)
            {
                return BadRequest("El radio debe ser mayor a 0");
            }

            var resultadoArea = _calculosLogic.AreaCirculoR(objeto.Dato);

            return Ok(new
            {
                area = resultadoArea
            });
        }

        [HttpPost]
        [Route("AreaCirculoDiametro")]
        public IActionResult AreaCirculoDiametro([FromBody] CirculoDTOs objeto)
        {
            if (objeto.Dato <= 0)
            {
                return BadRequest("El radio debe ser mayor a 0");
            }

            var resultadoArea = _calculosLogic.AreaCirculoD(objeto.Dato);

            return Ok(new
            {
                area = resultadoArea
            });
        }

        [HttpPost]
        [Route("Circuferencia")]
        public IActionResult CalcularCircuferencia([FromBody] CirculoDTOs objeto)
        {
            if (objeto.Dato <= 0)
            {
                return BadRequest("El radio debe ser mayor a 0");
            }

            var resultadoCircuferencia = _calculosLogic.Circuferencia(objeto.Dato);

            return Ok(
                new
                {
                    resultado = resultadoCircuferencia
                });
        }
        [HttpPost]
        [Route("CircuferenciaDiametro")]
        public IActionResult CalcularCircuferenciaD([FromBody] CirculoDTOs objeto)
        {
            if (objeto.Dato <= 0)
            {
                return BadRequest("El radio debe ser mayor a 0");
            }

            var resultadoCircuferencia = _calculosLogic.Circuferencia(objeto.Dato);

            return Ok(
                new
                {
                    resultado = resultadoCircuferencia
                });
        }
    }
}
