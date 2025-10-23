namespace MiWebAPI.Models
{
    public class Cliente
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Referencia { get; set; }

        public Cliente(string nombre, string telefono, string direccion, string referencia)
        {
            Nombre = nombre;
            Telefono = telefono;
            Direccion = direccion;
            Referencia = referencia;
        }

        public string ObtenerResumen()
        {
            return $"{Nombre} | {Telefono} | {Direccion} | Ref: {Referencia}";
        }
    }
}