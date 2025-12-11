using ControlProyectos.Controlador;
using ControlProyectos.Modelos;

namespace ControlProyectos.Vistas
{
    public partial class FrmProyectos : Form
    {
        private readonly ProyectoControlador _control = new ProyectoControlador();
        private readonly ClienteControlador _clientesControl = new ClienteControlador();
        private int idSeleccionado = 0;

        public FrmProyectos()
        {
            InitializeComponent();
            CargarClientes();
            CargarDatos();
        }

        private void CargarClientes()
        {
            cmbCliente.DataSource = _clientesControl.Listar();
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "IdCliente";
        }

        private void CargarDatos()
        {
            dgvDatos.DataSource = _control.Listar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Proyecto p = new Proyecto
            {
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                FechaInicio = dtInicio.Value,
                FechaFin = dtFin.Value,
                IdCliente = (int)cmbCliente.SelectedValue
            };

            _control.Crear(p);
            CargarDatos();
            Limpiar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;

            Proyecto p = new Proyecto
            {
                IdProyecto = idSeleccionado,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                FechaInicio = dtInicio.Value,
                FechaFin = dtFin.Value,
                IdCliente = (int)cmbCliente.SelectedValue
            };

            _control.Actualizar(p);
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
            idSeleccionado = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IdProyecto"].Value);
            txtNombre.Text = dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString();
            txtDescripcion.Text = dgvDatos.CurrentRow.Cells["Descripcion"].Value.ToString();
            dtInicio.Value = Convert.ToDateTime(dgvDatos.CurrentRow.Cells["FechaInicio"].Value);
            dtFin.Value = Convert.ToDateTime(dgvDatos.CurrentRow.Cells["FechaFin"].Value);
            cmbCliente.SelectedValue = dgvDatos.CurrentRow.Cells["IdCliente"].Value;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
        }
    }
}
