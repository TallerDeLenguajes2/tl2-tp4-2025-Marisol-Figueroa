using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace MiCadeteria
{
    public class AccesoADatosJSON : IAccesoADatos
    {
        public List<Cadete> LeerCadetes(string path)
        {
            if (!File.Exists(path)) return new List<Cadete>();
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Cadete>>(json) ?? new List<Cadete>();
        }

        public void GuardarCadetes(string path, List<Cadete> cadetes)
        {
            string json = JsonSerializer.Serialize(cadetes, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}