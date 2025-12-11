namespace ControlProyectos.Vistas
{
    partial class FrmProyectos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            dtInicio = new DateTimePicker();
            dtFin = new DateTimePicker();
            cmbCliente = new ComboBox();
            dgvDatos = new DataGridView();
            btnGuardar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(20, 20);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre Proyecto";
            txtNombre.Size = new Size(200, 31);
            txtNombre.TabIndex = 0;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(20, 55);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.PlaceholderText = "Descripción";
            txtDescripcion.Size = new Size(200, 31);
            txtDescripcion.TabIndex = 1;
            // 
            // dtInicio
            // 
            dtInicio.Location = new Point(20, 90);
            dtInicio.Name = "dtInicio";
            dtInicio.Size = new Size(200, 31);
            dtInicio.TabIndex = 2;
            // 
            // dtFin
            // 
            dtFin.Location = new Point(20, 125);
            dtFin.Name = "dtFin";
            dtFin.Size = new Size(200, 31);
            dtFin.TabIndex = 3;
            // 
            // cmbCliente
            // 
            cmbCliente.Location = new Point(20, 160);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(200, 33);
            cmbCliente.TabIndex = 4;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeight = 34;
            dgvDatos.Location = new Point(250, 20);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.Size = new Size(500, 300);
            dgvDatos.TabIndex = 5;
            dgvDatos.CellClick += dgvDatos_CellClick;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(20, 210);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(84, 29);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(110, 210);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(101, 29);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Modificar";
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(20, 245);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(84, 33);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(110, 245);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(101, 33);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FrmProyectos
            // 
            ClientSize = new Size(780, 350);
            Controls.Add(txtNombre);
            Controls.Add(txtDescripcion);
            Controls.Add(dtInicio);
            Controls.Add(dtFin);
            Controls.Add(cmbCliente);
            Controls.Add(dgvDatos);
            Controls.Add(btnGuardar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Name = "FrmProyectos";
            Text = "Gestión de Proyectos";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private DateTimePicker dtInicio;
        private DateTimePicker dtFin;
        private ComboBox cmbCliente;
        private DataGridView dgvDatos;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
    }
}
