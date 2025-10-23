using System;
using System.Collections.Generic;
using System.Linq;

namespace MiCadeteria
{
    public class Cadeteria
    {
        public string Nombre { get; private set; }
        public string Telefono { get; private set; }
        public List<Cadete> Cadetes { get; private set; }
        public List<Pedido> Pedidos { get; private set; }

        public Cadeteria(string nombre, string telefono, List<Cadete> cadetes)
        {
            Nombre = nombre;
            Telefono = telefono;
            Cadetes = cadetes;
            Pedidos = new List<Pedido>();
        }

        public string MostrarNombreCadeteria()
        {
            return Nombre;
        }

        public string AgregarPedido(string nombreCliente, string telefono, string direccion, string referencia, string observacion)
        {
            int id = Pedidos.Count + 1;
            var cliente = new Cliente(nombreCliente, telefono, direccion, referencia);
            var pedido = new Pedido(id, observacion, cliente);
            Pedidos.Add(pedido);
            return $"Pedido creado con ID {id}";
        }

        public string AsignarCadeteAPedido(int idCadete, int idPedido)
        {
            var cadete = Cadetes.FirstOrDefault(c => c.Id == idCadete);
            var pedido = Pedidos.FirstOrDefault(p => p.Numero == idPedido);

            if (cadete == null || pedido == null)
                return "Cadete o pedido no encontrado.";

            pedido.AsignarCadete(cadete);
            return $"Pedido {idPedido} asignado a {cadete.Nombre}.";
        }

        public string CambiarEstadoPedido(int idPedido, int nuevoEstado)
        {
            var pedido = Pedidos.FirstOrDefault(p => p.Numero == idPedido);
            if (pedido == null) return "Pedido no encontrado.";

            pedido.CambiarEstado((EstadoPedido)nuevoEstado);
            return $"Estado del pedido {idPedido} cambiado a {pedido.Estado}.";
        }

        public double JornalACobrar(int idCadete)
        {
            return Pedidos
                .Where(p => p.CadeteAsignado != null && p.CadeteAsignado.Id == idCadete && p.Estado == EstadoPedido.Entregado)
                .Count() * 500.0;
        }

        public List<string> ObtenerPedidos()
        {
            return Pedidos.Select(p => p.ObtenerResumen()).ToList();
        }

        public List<string> ObtenerCadetes()
        {
            return Cadetes.Select(c => c.ObtenerResumen()).ToList();
        }

        public List<string> GenerarInforme()
        {
            var informe = new List<string>();
            informe.Add("-- INFORME DE JORNADA --");

            int totalEntregados = 0;
            double totalJornal = 0.0;

            foreach (var cad in Cadetes)
            {
                double jornal = JornalACobrar(cad.Id);
                int entregados = Pedidos.Count(p => p.CadeteAsignado == cad && p.Estado == EstadoPedido.Entregado);
                informe.Add($"{cad.Nombre}: {entregados} entregados | Jornal ${jornal}");
                totalEntregados += entregados;
                totalJornal += jornal;
            }

            double promedio = Cadetes.Count > 0 ? (double)totalEntregados / Cadetes.Count : 0;
            informe.Add($"Total entregados: {totalEntregados} | Total jornal: ${totalJornal} | Promedio: {promedio:0.00}");

            return informe;
        }
    }
}
