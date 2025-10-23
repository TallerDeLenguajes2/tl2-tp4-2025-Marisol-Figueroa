using System.Text.Json;
using MiWebAPI.Models;

namespace MiWebAPI.AccesoADatos
{
    public class AccesoADatosPedidos
    {
        private string rutaArchivo = "Datos/Pedidos.json";

        public List<Pedido> Obtener()
        {
            if (File.Exists(rutaArchivo))
            {
                string json = File.ReadAllText(rutaArchivo);
                var pedidos = JsonSerializer.Deserialize<List<Pedido>>(json);
                return pedidos ?? new List<Pedido>();
            }
            return new List<Pedido>();
        }

        public void Guardar(List<Pedido> pedidos)
        {
            string json = JsonSerializer.Serialize(pedidos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaArchivo, json);
        }
    }
}
