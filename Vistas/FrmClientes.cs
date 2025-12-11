using ControlProyectos.Controlador;
using ControlProyectos.Modelos;

namespace ControlProyectos.Vistas
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteControlador _control = new ClienteControlador();
        private int idSeleccionado = 0;

        public FrmClientes()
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
            Cliente c = new Cliente
            {
                Nombre = txtNombre.Text,
                Email = txtEmail.Text,
                Telefono = txtTelefono.Text
            };

            _control.Crear(c);
            CargarDatos();
            Limpiar();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0) return;

            Cliente c = new Cliente
            {
                IdCliente = idSeleccionado,
                Nombre = txtNombre.Text,
                Email = txtEmail.Text,
                Telefono = txtTelefono.Text
            };

            _control.Actualizar(c);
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
            idSeleccionado = Convert.ToInt32(dgvDatos.CurrentRow.Cells["IdCliente"].Value);

            txtNombre.Text = dgvDatos.CurrentRow.Cells["Nombre"].Value.ToString();
            txtEmail.Text = dgvDatos.CurrentRow.Cells["Email"].Value.ToString();
            txtTelefono.Text = dgvDatos.CurrentRow.Cells["Telefono"].Value.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
        }
    }
}

