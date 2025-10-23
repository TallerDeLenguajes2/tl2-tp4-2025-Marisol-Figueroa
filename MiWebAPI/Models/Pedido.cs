namespace MiWebAPI.Models
{
    public enum EstadoPedido
    {
        Pendiente,
        Asignado,
        Entregado
    }

    public class Pedido
    {
        public int Numero { get; set; }
        public string Observacion { get;set; }
        public Cliente Cliente { get;set; }
        public EstadoPedido Estado { get; set; }
        public Cadete? CadeteAsignado { get; set; }

        public Pedido(int numero, string observacion, Cliente cliente)
        {
            Numero = numero;
            Observacion = observacion;
            Cliente = cliente;
            Estado = EstadoPedido.Pendiente;
        }

        public void CambiarEstado(EstadoPedido nuevoEstado)
        {
            Estado = nuevoEstado;
        }

        public void AsignarCadete(Cadete cadete)
        {
            CadeteAsignado = cadete;
        }

        public string ObtenerResumen()
        {
            string cad = CadeteAsignado != null ? CadeteAsignado.Nombre : "Sin asignar";
            return $"Pedido #{Numero} - {Estado} - Cadete: {cad} - Cliente: {Cliente.Nombre}";
        }
    }
}
