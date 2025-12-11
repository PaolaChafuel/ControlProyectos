using ControlProyectos.Modelos;

namespace ControlProyectos.Controlador
{
    public class ClienteControlador
    {
        private readonly ApplicationDbContext _context = new();

        public List<Cliente> Listar() => _context.Clientes.ToList();

        public void Crear(Cliente c)
        {
            _context.Clientes.Add(c);
            _context.SaveChanges();
        }

        public void Actualizar(Cliente c)
        {
            _context.Clientes.Update(c);
            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var cliente = _context.Clientes.Find(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                _context.SaveChanges();
            }
        }
    }
}
