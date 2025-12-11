namespace ControlProyectos.Modelos
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string? Nombre { get; set; }
        public string? Cargo { get; set; }
        public string? Email { get; set; }

        // Relación: un empleado puede tener muchas tareas
        public List<Tarea> Tareas { get; set; } = new();
    }
}

