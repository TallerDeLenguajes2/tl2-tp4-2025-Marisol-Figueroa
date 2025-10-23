using System.Collections.Generic;

namespace MiCadeteria
{
    public interface IAccesoADatos
    {
        List<Cadete> LeerCadetes(string path);
        void GuardarCadetes(string path, List<Cadete> cadetes);
    }
}