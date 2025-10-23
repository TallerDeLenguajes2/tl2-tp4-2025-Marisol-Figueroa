using System.Text.Json;
using MiWebAPI.Models;

namespace MiWebAPI.AccesoADatos
{
    public class AccesoADatosCadetes
    {
        private string rutaArchivo = "Datos/Cadetes.json";

        public List<Cadete> Obtener()
        {
            if (File.Exists(rutaArchivo))
            {
                string json = File.ReadAllText(rutaArchivo);
                var cadetes = JsonSerializer.Deserialize<List<Cadete>>(json);
                return cadetes ?? new List<Cadete>();
            }
            return new List<Cadete>();
        }
    }
}
