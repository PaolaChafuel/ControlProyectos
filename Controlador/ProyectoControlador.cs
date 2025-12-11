namespace ControlProyectos.Controlador
{
    using ControlProyectos.Modelos;
    using global::ControlProyectos.Modelos;
    using Microsoft.EntityFrameworkCore;

    public class ProyectoControlador
    {
        private readonly ApplicationDbContext _context = new();

        public List<Proyecto> Listar()
        {
            return _context.Proyectos
                .Include(c => c.Cliente)
                .ToList();
        }

        public void Crear(Proyecto p)
        {
            _context.Proyectos.Add(p);
            _context.SaveChanges();
        }

        public void Actualizar(Proyecto p)
        {
            _context.Proyectos.Update(p);
            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var p = _context.Proyectos.Find(id);
            if (p != null)
            {
                _context.Proyectos.Remove(p);
                _context.SaveChanges();
            }
        }
    }
}
