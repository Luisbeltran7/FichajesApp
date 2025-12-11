// Models/Fichaje.cs
namespace FichajesApp.Models
{
    public class Fichaje
    {
        public int FichajeId { get; set; }
        public int EmpleadoId { get; set; }
        public int TipoEventoId { get; set; }
        public DateTime FechaHora { get; set; }

        public Empleado? Empleado { get; set; } = null!;
        public TipoEventoJornada? TipoEventoJornada { get; set; } = null!;
    }
}