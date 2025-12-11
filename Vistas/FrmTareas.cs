using ControlProyectos.Controlador;
using ControlProyectos.Modelos;

namespace ControlProyectos.Vistas
{
    public partial class FrmTareas : Form
    {
        private readonly TareaControlador _control = new TareaControlador();
        private readonly ProyectoControlador _proyectos = new ProyectoControlador();
        private readonly EmpleadoControlador _empleados = new EmpleadoControlador();
        private int idSeleccionado = 0;

        public FrmTareas()
        {
            InitializeComponent();
            CargarCombos();
            CargarDatos();
        }

        private void CargarCombos()
        {
            cmbProyecto.DataSource = _proyectos.Listar();
            cmbProyecto.DisplayMember = "Nombre";
            cmbProyecto.ValueMember = "IdProyecto";

            cmbEmpleado.DataSource = _empleados.Listar();
            cmbEmpleado.DisplayMember = "Nombre";
            cmbEmpleado.ValueMember = "IdEmpleado";
        }

        private void CargarDatos()
        {
            dgvDatos.DataSource = _control.Listar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Tarea t = new Tarea
            {
                Nombre = txtNombre.Text,
                Estado = txtEstado.Text,
                FechaInicio = dtInicio.Value,
                FechaFin = dtFin.Value,
                IdProyecto = (int)cmbProyecto.SelectedValue,
                IdEmpleado = (int)cmbEmpleado.SelectedValue
            };

            _control.Crear(t);
            CargarDatos();
            Limpiar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;

            Tarea t = new Tarea
            {
                IdTarea = idSeleccionado,
                Nombre = txtNombre.Text,
                Estado = txtEstado.Text,
                FechaInicio = dtInicio.Value,
                FechaFin = dtFin.Value,
                IdProyecto = (int)cmbProyecto.SelectedValue,
                IdEmpleado = (int)cmbEmpleado.SelectedValue
            };

            _control.Actualizar(t);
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
            idSeleccionado = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IdTarea"].Value);
            txtNombre.Text = dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString();
            txtEstado.Text = dgvDatos.CurrentRow.Cells["Estado"].Value.ToString();
            dtInicio.Value = Convert.ToDateTime(dgvDatos.CurrentRow.Cells["FechaInicio"].Value);
            dtFin.Value = Convert.ToDateTime(dgvDatos.CurrentRow.Cells["FechaFin"].Value);
            cmbProyecto.SelectedValue = dgvDatos.CurrentRow.Cells["IdProyecto"].Value;
            cmbEmpleado.SelectedValue = dgvDatos.CurrentRow.Cells["IdEmpleado"].Value;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtEstado.Clear();
        }
    }
}

