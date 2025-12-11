
namespace ControlProyectos.Modelos
{
    public class Proyecto
    {
        public int IdProyecto { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        // FK hacia Cliente
        public int IdCliente { get; set; }
        public Cliente? Cliente { get; set; }

        // Un proyecto tiene muchas tareas
        public List<Tarea> Tareas { get; set; } = new();
    }
}
