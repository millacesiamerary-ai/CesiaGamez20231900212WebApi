using CesiaGamez20231900212.Models;
using CesiaGamez20231900212.Services.Application;
using Microsoft.AspNetCore.Mvc;

namespace CesiaGamez20231900212.Controllers
{
    [Route("api/CancionesController")]
    [ApiController]
    public class CancionesController : ControllerBase
    {
        private readonly CancionAppService cancionAppService;

        public CancionesController(CancionAppService cancionAppService)
        {
            this.cancionAppService = cancionAppService;
        }

        [HttpGet("ListarCanciones")]
        public IActionResult ObtenerCanciones()
        {
            List<Cancion> canciones = cancionAppService.ObtenerCanciones();
            return Ok(canciones);
        }

        [HttpGet]
        [Route("ObtenerCancionPorId/{id}")]
        public IActionResult ObtenerCancionPorId([FromRoute] int id)
        {
            return Ok(cancionAppService.ObtenerCancionPorId(id));
        }

        [HttpPost]
        [Route("AgregarCancion")]
        public IActionResult GuardarCancion([FromBody] Cancion cancion)
        {
            cancionAppService.GuardarCancion(cancion);
            return Ok("Cancion agregada exitosamente.");
        }

        [HttpPut]
        [Route("ActualizarCancion")]
        public IActionResult ActualizarCancion([FromBody] Cancion cancion)
        {
            cancionAppService.ActualizarCancion(cancion);
            return Ok("Cancion actualizada exitosamente.");
        }

        [HttpDelete]
        [Route("EliminarCancion/{id}")]
        public IActionResult EliminarCancion([FromRoute] int id)
        {
            cancionAppService.EliminarCancion(id);
            return Ok("Cancion eliminada exitosamente.");
        }
    }
}