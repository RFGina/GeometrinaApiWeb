using GeometrinaApiWeb.Logic;
using GeometrinaApiWeb.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeometrinaApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuadradoController : ControllerBase
    {
        private readonly Calculos2D _calculosLogic;

        public CuadradoController(Calculos2D calculosLogic)
        {
            _calculosLogic = calculosLogic;
        }

        [HttpPost]
        [Route("AreaCuadrado")]
        public IActionResult CalcularCuadrado([FromBody] CuadradoDTOs objeto)
        {
            if (objeto.Lado <= 0)
                return BadRequest("El lado debe ser mayor a cero.");

            
            var resultadoArea = _calculosLogic.AreaCuadrado(objeto.Lado);

            
            return Ok(new
            {
                area = resultadoArea,
               
            });
        }

        [HttpPost]
        [Route("PerimetroCuadrado")]

        public IActionResult CalcularPerimetro([FromBody] CuadradoDTOs objeto)
        {
            if(objeto.Lado <= 0)
            {
                return BadRequest("El lado debe ser mayor a 0");
            }

            var PerimetroResultado = _calculosLogic.PerimetroCuadrado(objeto.Lado);

            return Ok(new
            {
                PerimetroResult = PerimetroResultado
            });
        }

        [HttpPost]
        [Route("DiagonalCuadrado")]

        public IActionResult CalcularDiagonal([FromBody] CuadradoDTOs objeto)
        {
            if(objeto.Lado <= 0)
            {
                return BadRequest("El lado debe ser mayor a 0");
            }

            var DiagonalResultado = _calculosLogic.PerimetroCuadrado(objeto.Lado);

            return Ok(new
            {
                Diagonal = DiagonalResultado
            });
        }
    }

}
