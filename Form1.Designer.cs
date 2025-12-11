namespace ControlProyectos
{
    partial class Form1
    {
        private Button btnClientes;
        private Button btnEmpleados;
        private Button btnProyectos;
        private Button btnTareas;

        private void InitializeComponent()
        {
            btnClientes = new Button();
            btnEmpleados = new Button();
            btnProyectos = new Button();
            btnTareas = new Button();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(95, 66);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(150, 40);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.Click += btnClientes_Click;
            // 
            // btnEmpleados
            // 
            btnEmpleados.Location = new Point(95, 116);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Size = new Size(150, 40);
            btnEmpleados.TabIndex = 1;
            btnEmpleados.Text = "Empleados";
            btnEmpleados.Click += btnEmpleados_Click;
            // 
            // btnProyectos
            // 
            btnProyectos.Location = new Point(95, 166);
            btnProyectos.Name = "btnProyectos";
            btnProyectos.Size = new Size(150, 40);
            btnProyectos.TabIndex = 2;
            btnProyectos.Text = "Proyectos";
            btnProyectos.Click += btnProyectos_Click;
            // 
            // btnTareas
            // 
            btnTareas.Location = new Point(95, 216);
            btnTareas.Name = "btnTareas";
            btnTareas.Size = new Size(150, 40);
            btnTareas.TabIndex = 3;
            btnTareas.Text = "Tareas";
            btnTareas.Click += btnTareas_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(331, 298);
            Controls.Add(btnClientes);
            Controls.Add(btnEmpleados);
            Controls.Add(btnProyectos);
            Controls.Add(btnTareas);
            Name = "Form1";
            Text = "Menú Principal";
            ResumeLayout(false);
        }
    }
}
