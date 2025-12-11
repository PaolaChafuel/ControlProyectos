namespace ControlProyectos.Controlador
{
    using ControlProyectos.Modelos;
    using global::ControlProyectos.Modelos;

    public class EmpleadoControlador
    {
        private readonly ApplicationDbContext _context = new();

        public List<Empleado> Listar() => _context.Empleados.ToList();

        public void Crear(Empleado e)
        {
            _context.Empleados.Add(e);
            _context.SaveChanges();
        }

        public void Actualizar(Empleado e)
        {
            _context.Empleados.Update(e);
            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var emp = _context.Empleados.Find(id);
            if (emp != null)
            {
                _context.Empleados.Remove(emp);
                _context.SaveChanges();
            }
        }
    }
}
