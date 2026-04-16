using GeometrinaApiWeb.Logic;
using GeometrinaApiWeb.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GeometrinaApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrapecioController : ControllerBase
    {
        private readonly Calculos2D _calculosLogic;

        public TrapecioController(Calculos2D calculosLogic)
        {
            _calculosLogic = calculosLogic;
        }

        [HttpPost]
        [Route("AreaTrapecio")]

        public IActionResult AreaTrapecio([FromBody] TrapecioDTOs objeto)
        {
            if (objeto.BaseMayor <= 0 || objeto.BaseMenor <= 0 || objeto.Altura <= 0)
            {
                return BadRequest("Los datos deben ser mayor a 0");
            }

            var AreaResultado = _calculosLogic.AreaTrapecio(objeto.BaseMayor, objeto.BaseMenor, objeto.Altura);

            return Ok(new
            {
                Area = AreaResultado
            });
        }
    }
}
