namespace ControlProyectos.Vistas
    {
        partial class FrmEmpleados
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
            txtCargo = new TextBox();
            txtEmail = new TextBox();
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
            txtNombre.PlaceholderText = "Nombre";
            txtNombre.Size = new Size(200, 31);
            txtNombre.TabIndex = 0;
            // 
            // txtCargo
            // 
            txtCargo.Location = new Point(20, 55);
            txtCargo.Name = "txtCargo";
            txtCargo.PlaceholderText = "Cargo";
            txtCargo.Size = new Size(200, 31);
            txtCargo.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(20, 90);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(200, 31);
            txtEmail.TabIndex = 2;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeight = 34;
            dgvDatos.Location = new Point(250, 20);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.Size = new Size(500, 300);
            dgvDatos.TabIndex = 3;
            dgvDatos.CellClick += dgvDatos_CellClick;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(20, 140);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(92, 32);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(110, 140);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(110, 32);
            btnModificar.TabIndex = 5;
            btnModificar.Text = "Modificar";
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(20, 188);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(92, 36);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(110, 188);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 36);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // FrmEmpleados
            // 
            ClientSize = new Size(780, 350);
            Controls.Add(txtNombre);
            Controls.Add(txtCargo);
            Controls.Add(txtEmail);
            Controls.Add(dgvDatos);
            Controls.Add(btnGuardar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Name = "FrmEmpleados";
            Text = "Gestión de Empleados";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtNombre;
            private TextBox txtCargo;
            private TextBox txtEmail;
            private DataGridView dgvDatos;
            private Button btnGuardar;
            private Button btnModificar;
            private Button btnEliminar;
            private Button btnLimpiar;
        }
    }
