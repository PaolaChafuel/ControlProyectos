namespace ControlProyectos.Vistas
{
    partial class FrmReporteEmpleado
    {
        private ComboBox cmbEmpleado;
        private Button btnGenerar;
        private DataGridView dgvDatos;

        private void InitializeComponent()
        {
            cmbEmpleado = new ComboBox();
            btnGenerar = new Button();
            dgvDatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.Location = new Point(20, 20);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(200, 33);
            cmbEmpleado.TabIndex = 0;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(230, 20);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(100, 33);
            btnGenerar.TabIndex = 1;
            btnGenerar.Text = "Generar";
            btnGenerar.Click += btnGenerar_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeight = 34;
            dgvDatos.Location = new Point(20, 60);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.Size = new Size(600, 300);
            dgvDatos.TabIndex = 2;
            // 
            // FrmReporteEmpleado
            // 
            ClientSize = new Size(650, 380);
            Controls.Add(cmbEmpleado);
            Controls.Add(btnGenerar);
            Controls.Add(dgvDatos);
            Name = "FrmReporteEmpleado";
            Text = "Reporte por Empleado";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }
    }
}
