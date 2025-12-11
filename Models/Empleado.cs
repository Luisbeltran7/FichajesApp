// Models/Empleado.cs
namespace FichajesApp.Models
{
    public class Empleado
    {
        public int EmpleadoId { get; set; }
        public string Nombre { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string? NIF { get; set; }
        public string? CodigoEmpleado { get; set; }
        public bool Activo { get; set; }
        public DateTime? FechaAlta { get; set; }
        public DateTime? FechaBaja { get; set; }

        public ICollection<Fichaje>? Fichajes { get; set; }
    }
}