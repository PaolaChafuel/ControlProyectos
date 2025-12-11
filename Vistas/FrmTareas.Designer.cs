namespace ControlProyectos.Vistas
{
    partial class FrmTareas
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
            txtEstado = new TextBox();
            dtInicio = new DateTimePicker();
            dtFin = new DateTimePicker();
            cmbProyecto = new ComboBox();
            cmbEmpleado = new ComboBox();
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
            txtNombre.PlaceholderText = "Nombre Tarea";
            txtNombre.Size = new Size(200, 31);
            txtNombre.TabIndex = 0;
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(20, 55);
            txtEstado.Name = "txtEstado";
            txtEstado.PlaceholderText = "Estado";
            txtEstado.Size = new Size(200, 31);
            txtEstado.TabIndex = 1;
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
            // cmbProyecto
            // 
            cmbProyecto.Location = new Point(20, 160);
            cmbProyecto.Name = "cmbProyecto";
            cmbProyecto.Size = new Size(200, 33);
            cmbProyecto.TabIndex = 4;
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.Location = new Point(20, 195);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(200, 33);
            cmbEmpleado.TabIndex = 5;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeight = 34;
            dgvDatos.Location = new Point(250, 20);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.Size = new Size(500, 300);
            dgvDatos.TabIndex = 6;
            dgvDatos.CellClick += dgvDatos_CellClick;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(20, 240);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(84, 29);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(110, 240);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(97, 29);
            btnModificar.TabIndex = 8;
            btnModificar.Text = "Modificar";
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(20, 275);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(84, 33);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(110, 275);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(97, 33);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FrmTareas
            // 
            ClientSize = new Size(780, 350);
            Controls.Add(txtNombre);
            Controls.Add(txtEstado);
            Controls.Add(dtInicio);
            Controls.Add(dtFin);
            Controls.Add(cmbProyecto);
            Controls.Add(cmbEmpleado);
            Controls.Add(dgvDatos);
            Controls.Add(btnGuardar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Name = "FrmTareas";
            Text = "Gestión de Tareas";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtNombre;
        private TextBox txtEstado;
        private DateTimePicker dtInicio;
        private DateTimePicker dtFin;
        private ComboBox cmbProyecto;
        private ComboBox cmbEmpleado;
        private DataGridView dgvDatos;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
    }
}
