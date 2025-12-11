namespace ControlProyectos.Modelos
{
    public class Tarea
    {
        public int IdTarea { get; set; }
        public string? Nombre { get; set; }
        public string? Estado { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        // FK hacia Proyecto
        public int IdProyecto { get; set; }
        public Proyecto? Proyecto { get; set; }

        // FK hacia Empleado
        public int IdEmpleado { get; set; }
        public Empleado? Empleado { get; set; }
    }
}
