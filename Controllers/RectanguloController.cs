using GeometrinaApiWeb.Logic;
using GeometrinaApiWeb.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeometrinaApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RectanguloController : ControllerBase
    {
            private readonly Calculos2D _calculosLogic;

            public RectanguloController(Calculos2D calculosLogic)
            {
                _calculosLogic = calculosLogic;
            }

            [HttpPost]
            [Route("AreaRectangulo")]
            public IActionResult CalcularRectangulo([FromBody] RectanguloDTOs objeto)
            {
                
                if (objeto.Base <= 0 || objeto.Altura <= 0)
                {
                    return BadRequest("Tanto la base como la altura deben ser mayores a cero.");
                }

                
                var resultadoArea = _calculosLogic.AreaRectangulo(objeto.Base, objeto.Altura);

                
                return Ok(new
                {
                    area = resultadoArea
                });
            }

        [HttpPost]
        [Route("PerimetroRectangulo")]

        public IActionResult CalcularPerimetro([FromBody] RectanguloDTOs objeto)
        {
            if(objeto.Base <= 0 || objeto.Altura <= 0)
            {
                return BadRequest("La base y la altura deben ser mayores de 0");
            }

            var PerimetroResultado = _calculosLogic.PerimetroRectangulo(objeto.Base, objeto.Altura);

            return Ok(new
            {
                resultado = PerimetroResultado
            });
        }

        [HttpPost]
        [Route("DiagonalRectangulo")]
        public IActionResult CalcularDiagonal([FromBody] RectanguloDTOs objeto)
        {
            if(objeto.Base <= 0 || objeto.Altura <= 0)
            {
                return BadRequest("La base o altura debe ser mayor a 0");
            }

            var DiagonalResultado = _calculosLogic.DiagonalRectangulo(objeto.Base, objeto.Altura);

            return Ok(new
            {
                Resultado = DiagonalResultado
            });
        }
    

    }
}
