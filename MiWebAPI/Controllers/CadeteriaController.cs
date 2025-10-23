using Microsoft.AspNetCore.Mvc;
using MiWebAPI.Models;
using MiWebAPI.AccesoADatos;

namespace MiWebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CadeteriaController : ControllerBase
    {
        private Cadeteria cadeteria;
        private AccesoADatosCadeteria ADCadeteria;
        private AccesoADatosCadetes ADCadetes;
        private AccesoADatosPedidos ADPedidos;

        public CadeteriaController()
        {
            ADCadeteria = new AccesoADatosCadeteria();
            ADCadetes = new AccesoADatosCadetes();
            ADPedidos = new AccesoADatosPedidos();

            cadeteria = ADCadeteria.Obtener();
            cadeteria.AgregarListaCadetes(ADCadetes.Obtener());
            cadeteria.AgregarListaPedidos(ADPedidos.Obtener());
        }

        [HttpGet("Pedidos")]
        public ActionResult<IEnumerable<Pedido>> GetPedidos()
        {
            return Ok(cadeteria.ListaPedidos());
        }

      
        [HttpPost("DarAltaPedido")]
        public ActionResult<string> DarAltaPedido(Pedido nuevoPedido)
        {
            cadeteria.DarAltaPedido(nuevoPedido);
            ADPedidos.Guardar(cadeteria.ListaPedidos());
            return Created("", "Pedido dado de alta exitosamente");
        }

    
        [HttpPut("CambiarEstado/{id}")]
        public ActionResult CambiarEstado(int id, EstadoPedido nuevoEstado)
        {
            var pedido = cadeteria.BuscarPedido(id);
            if (pedido == null) return NotFound();

            pedido.Estado = nuevoEstado;
            ADPedidos.Guardar(cadeteria.ListaPedidos());
            return Ok("Estado actualizado correctamente");
        }

        
        [HttpPut("AsignarPedido")]
        public ActionResult AsignarPedido(int idPedido, int idCadete)
        {
            cadeteria.AsignarPedido(idPedido, idCadete);
            ADPedidos.Guardar(cadeteria.ListaPedidos());
            return Ok("Pedido asignado correctamente");
        }

        
        [HttpPut("CambiarCadete")]
        public ActionResult CambiarCadete(int idPedido, int idNuevoCadete)
        {
            cadeteria.CambiarCadete(idPedido, idNuevoCadete);
            ADPedidos.Guardar(cadeteria.ListaPedidos());
            return Ok("Pedido reasignado correctamente");
        }
    }
}
