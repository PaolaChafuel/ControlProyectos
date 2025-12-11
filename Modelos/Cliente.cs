using System.ComponentModel.DataAnnotations;

namespace ControlProyectos.Modelos
{
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }
        public string? Nombre { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }

        public List<Proyecto> Proyectos { get; set; } = new();
    }
}
