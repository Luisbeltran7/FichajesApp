// Models/TipoEventoJornada.cs
namespace FichajesApp.Models
{
    public class TipoEventoJornada
    {
        public int TipoEventoId { get; set; }
        public string Codigo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;

        public ICollection<Fichaje>? Fichajes { get; set; }
    }
}