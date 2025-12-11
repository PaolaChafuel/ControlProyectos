using ControlProyectos.Controlador;
using ControlProyectos.Modelos;

namespace ControlProyectos.Vistas
{
    public partial class FrmEmpleados : Form
    {
        private readonly EmpleadoControlador _control = new EmpleadoControlador();
        private int idSeleccionado = 0;

        public FrmEmpleados()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            dgvDatos.DataSource = _control.Listar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Empleado emp = new Empleado
            {
                Nombre = txtNombre.Text,
                Cargo = txtCargo.Text,
                Email = txtEmail.Text
            };

            _control.Crear(emp);
            CargarDatos();
            Limpiar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;

            Empleado emp = new Empleado
            {
                IdEmpleado = idSeleccionado,
                Nombre = txtNombre.Text,
                Cargo = txtCargo.Text,
                Email = txtEmail.Text
            };

            _control.Actualizar(emp);
            CargarDatos();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;

            _control.Eliminar(idSeleccionado);
            CargarDatos();
            Limpiar();
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDatos.CurrentRow == null) return;

            idSeleccionado = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IdEmpleado"].Value);
            txtNombre.Text = dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString();
            txtCargo.Text = dgvDatos.CurrentRow.Cells["Cargo"].Value.ToString();
            txtEmail.Text = dgvDatos.CurrentRow.Cells["Email"].Value.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtCargo.Clear();
            txtEmail.Clear();
            txtNombre.Focus();
        }
    }
}

