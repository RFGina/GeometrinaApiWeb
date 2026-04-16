using GeometrinaApiWeb.Logic;
using GeometrinaApiWeb.Models;
using GeometrinaApiWeb.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeometrinaApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrianguloController : ControllerBase
    {
        private readonly Calculos2D _calculosLogic;

        public TrianguloController(Calculos2D calculosLogic)
        {
            _calculosLogic = calculosLogic;
        }

        [HttpPost]
        [Route("AreaTriangulo")]
        public IActionResult CalcularAreaTriangulo([FromBody] TrianguloDTOs objeto)
        {
            if(objeto.Base <= 0 || objeto.Altura <= 0)
            {
                return BadRequest("La base y la altura deben ser mayor a 0");
            }

            var resultadoArea = _calculosLogic.AreaTriangulo(objeto.Base, objeto.Altura);

            return Ok(new
            {
                area = resultadoArea
            });
        }

    }
}
