using System.IO;
using System.Text.Json;
using MiWebAPI.Models;

namespace MiWebAPI.AccesoADatos
{
    public class AccesoADatosCadeteria
    {
        private string path = "AccesoADatos/Cadeteria.json";

        public Cadeteria Obtener()
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<Cadeteria>(json) ?? new Cadeteria("Cadetería sin nombre", "000", new List<Cadete>());
            }
            else
            {
                return new Cadeteria("Cadetería sin nombre", "000", new List<Cadete>());
            }
        }
    }
}
