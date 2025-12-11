namespace ControlProyectos.Controlador
{
    using ControlProyectos.Modelos;
    using Microsoft.EntityFrameworkCore;

    public class TareaControlador
    {
        private readonly ApplicationDbContext _context = new();

        public List<Tarea> Listar()
        {
            return _context.Tareas
                .Include(p => p.Proyecto)
                .Include(e => e.Empleado)
                .ToList();
        }

        public void Crear(Tarea t)
        {
            _context.Tareas.Add(t);
            _context.SaveChanges();
        }

        public void Actualizar(Tarea t)
        {
            _context.Tareas.Update(t);
            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var t = _context.Tareas.Find(id);
            if (t != null)
            {
                _context.Tareas.Remove(t);
                _context.SaveChanges();
            }
        }
    }
}

