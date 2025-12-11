using ControlProyectos.Vistas;

namespace ControlProyectos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new FrmClientes().ShowDialog();
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            new FrmEmpleados().ShowDialog();
        }

        private void btnProyectos_Click(object sender, EventArgs e)
        {
            new FrmProyectos().ShowDialog();
        }

        private void btnTareas_Click(object sender, EventArgs e)
        {
            new FrmTareas().ShowDialog();
        }
    }
}