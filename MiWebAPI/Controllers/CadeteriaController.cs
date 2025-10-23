using Microsoft.AspNetCore.Mvc;
using MiCadeteria;
using System.Collections.Generic;

namespace MiCadeteria
{
    [ApiController]
    [Route("api/[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private static Cadeteria cadeteria;

        static CadeteriaController()
        {
            IAccesoADatos acceso = new AccesoADatosJSON();
            var cadetes = acceso.LeerCadetes("cadetes.json");
            cadeteria = new Cadeteria("Cadetería Uno", "381-5555555", cadetes);
        }

        //Gets//

       [HttpGet("Pedidos")]
        public ActionResult<List<string>> GetPedidos()
        {
            var pedidos = cadeteria.ObtenerPedidos();
            return Ok(pedidos);
        }

        [HttpGet("Cadetes")]
        public ActionResult<List<string>> GetCadetes()
        {
            var cadetes = cadeteria.ObtenerCadetes();
            return Ok(cadetes);
        }

        [HttpGet("Informe")]
        public ActionResult<List<string>> GetInforme()
        {
            var informe = cadeteria.GenerarInforme();
            return Ok(informe);
        }
        
        //Post//
     
        [HttpPost("AgregarPedido")]
        public IActionResult AgregarPedido([FromBody] Pedido pedido)
        {
            if (pedido == null)
                return BadRequest("El pedido no puede ser nulo.");

            
            pedido.Numero = cadeteria.Pedidos.Count + 1;
            pedido.Estado = EstadoPedido.Pendiente;

            cadeteria.Pedidos.Add(pedido);
            return CreatedAtAction(nameof(GetPedidos), new { id = pedido.Numero }, pedido);
        }

        //Put
        [HttpPut("AsignarPedido")]
        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            var resultado = cadeteria.AsignarCadeteAPedido(idCadete, idPedido);
            if (resultado.Contains("no encontrado"))
                return NotFound(resultado);
            return Ok(resultado);
        }

        
        [HttpPut("CambiarEstadoPedido")]
        public IActionResult CambiarEstadoPedido(int idPedido, int nuevoEstado)
        {
            var resultado = cadeteria.CambiarEstadoPedido(idPedido, nuevoEstado);
            if (resultado.Contains("no encontrado"))
                return NotFound(resultado);
            return Ok(resultado);
        }

       
        [HttpPut("CambiarCadetePedido")]
        public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
        {
            var pedido = cadeteria.Pedidos.FirstOrDefault(p => p.Numero == idPedido);
            var cadete = cadeteria.Cadetes.FirstOrDefault(c => c.Id == idNuevoCadete);

            if (pedido == null || cadete == null)
                return NotFound("Pedido o cadete no encontrado.");

            pedido.AsignarCadete(cadete);
            return Ok($"Pedido {idPedido} ahora asignado a {cadete.Nombre}.");
        }
    }
}


       