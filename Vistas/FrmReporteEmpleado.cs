using ControlProyectos.Controlador;

namespace ControlProyectos.Vistas
{
    public partial class FrmReporteEmpleado : Form
    {
        private readonly TareaControlador tareas = new();
        private readonly EmpleadoControlador empleados = new();

        public FrmReporteEmpleado()
        {
            InitializeComponent();
            CargarEmpleados();
        }

        private void CargarEmpleados()
        {
            cmbEmpleado.DataSource = empleados.Listar();
            cmbEmpleado.DisplayMember = "Nombre";
            cmbEmpleado.ValueMember = "IdEmpleado";
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            int id = (int)cmbEmpleado.SelectedValue;

            dgvDatos.DataSource = tareas.Listar()
                .Where(t => t.IdEmpleado == id)
                .ToList();
        }
    }
}
