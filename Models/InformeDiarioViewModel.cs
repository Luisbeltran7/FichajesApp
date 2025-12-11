namespace FichajesApp.Models;
public class InformeDiarioViewModel
{
    public int EmpleadoId { get; set; }
    public string NombreCompleto { get; set; } = null!;
    public DateTime Fecha { get; set; }

    public DateTime? PrimeraEntrada { get; set; }
    public DateTime? UltimaSalida { get; set; }

    public TimeSpan TiempoTrabajo { get; set; }
    public TimeSpan TiempoPausa { get; set; }
}
