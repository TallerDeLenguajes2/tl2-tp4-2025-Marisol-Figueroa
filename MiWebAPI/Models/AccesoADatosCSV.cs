using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MiCadeteria
{
    public class AccesoADatosCSV : IAccesoADatos
    {
        public List<Cadete> LeerCadetes(string path)
        {
            var lista = new List<Cadete>();
            if (!File.Exists(path)) return lista;

            foreach (var linea in File.ReadAllLines(path).Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                var datos = linea.Split(',');
                if (datos.Length == 4)
                {
                    int id = int.Parse(datos[0]);
                    lista.Add(new Cadete(id, datos[1], datos[2], datos[3]));
                }
            }
            return lista;
        }

        public void GuardarCadetes(string path, List<Cadete> cadetes)
        {
            var lineas = cadetes.Select(c => $"{c.Id},{c.Nombre},{c.Direccion},{c.Telefono}");
            File.WriteAllLines(path, lineas);
        }
    }
}