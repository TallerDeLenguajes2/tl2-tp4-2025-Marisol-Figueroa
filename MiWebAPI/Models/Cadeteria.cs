using System.Collections.Generic;
using System.Linq;

namespace MiWebAPI.Models
{
    public class Cadeteria
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public List<Cadete> ListaCadetes { get; set; }
        public List<Pedido> ListaDePedidos { get; set; }

        // Constructor
        public Cadeteria(string nombre, string telefono, List<Cadete> listaCadetes)
        {
            Nombre = nombre;
            Telefono = telefono;
            ListaCadetes = listaCadetes ?? new List<Cadete>();
            ListaDePedidos = new List<Pedido>();
        }

        // Método auxiliar para agregar la lista de cadetes
        public void AgregarListaCadetes(List<Cadete> cadetes)
        {
            ListaCadetes = cadetes ?? new List<Cadete>();
        }

        // Método auxiliar para agregar la lista de pedidos
        public void AgregarListaPedidos(List<Pedido> pedidos)
        {
            ListaDePedidos = pedidos ?? new List<Pedido>();
        }

        // Retornar lista de pedidos (getter usado por el controlador)
        public List<Pedido> ListaPedidos()
        {
            return ListaDePedidos;
        }

        // Dar de alta un nuevo pedido
        public void DarAltaPedido(Pedido nuevoPedido)
        {
            ListaDePedidos.Add(nuevoPedido);
        }

        // Buscar pedido por número
        public Pedido? BuscarPedido(int numero)
        {
            return ListaDePedidos.FirstOrDefault(p => p.Numero == numero);
        }

        // Asignar pedido a un cadete
        public void AsignarPedido(int numeroPedido, int idCadete)
        {
            var pedido = BuscarPedido(numeroPedido);
            var cadete = ListaCadetes.FirstOrDefault(c => c.Id == idCadete);

            if (pedido != null && cadete != null)
            {
                pedido.CadeteAsignado = cadete;
                pedido.Estado = EstadoPedido.Asignado;
            }
        }

        // Cambiar pedido a otro cadete
        public void CambiarCadete(int numeroPedido, int idNuevoCadete)
        {
            var pedido = BuscarPedido(numeroPedido);
            var nuevoCadete = ListaCadetes.FirstOrDefault(c => c.Id == idNuevoCadete);

            if (pedido != null && nuevoCadete != null)
            {
                pedido.CadeteAsignado = nuevoCadete;
            }
        }
    }
}
