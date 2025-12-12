namespace SistemaTareas
{
    partial class FormTareasPersonales
    {
        // ... (Sección de Dispose y components) ...

        private DataGridView dgvTareasPersonales;
        private GroupBox groupBox1;
        private Button btnSalir;
        private Button btnCancelar;
        private Button btnGuardar;
        private Button btnBorrar;
        private Button btnModificar;
        private Button btnNuevo;
        private ComboBox cboPrioridad;
        private ComboBox cboEstado;
        private TextBox txtDescripcion;
        private TextBox txtId;
        private Label labelPrioridad;
        private Label labelEstado;
        private Label labelDescripcion;
        private Label labelId;
        private TextBox txtBuscar;
        private ComboBox cboBuscar;
        private Button btnBuscar;

        // --- Método InitializeComponent() CORREGIDO Y COMPLETO ---
        private void InitializeComponent()
        {
            dgvTareasPersonales = new DataGridView();
            groupBox1 = new GroupBox();
            btnSalir = new Button();
            btnCancelar = new Button();
            btnGuardar = new Button();
            btnBorrar = new Button();
            btnModificar = new Button();
            btnNuevo = new Button();
            cboPrioridad = new ComboBox();
            cboEstado = new ComboBox();
            txtDescripcion = new TextBox();
            txtId = new TextBox();
            labelPrioridad = new Label();
            labelEstado = new Label();
            labelDescripcion = new Label();
            labelId = new Label();
            txtBuscar = new TextBox();
            cboBuscar = new ComboBox();
            btnBuscar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTareasPersonales).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTareasPersonales
            // 
            dgvTareasPersonales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTareasPersonales.Location = new Point(12, 262);
            dgvTareasPersonales.Name = "dgvTareasPersonales";
            dgvTareasPersonales.Size = new Size(683, 95);
            dgvTareasPersonales.TabIndex = 0;
            // 👈 CONEXIÓN RESTAURADA
            dgvTareasPersonales.SelectionChanged += new System.EventHandler(this.dgvTareasPersonales_SelectionChanged);
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSalir);
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Controls.Add(btnBorrar);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(btnNuevo);
            groupBox1.Controls.Add(cboPrioridad);
            groupBox1.Controls.Add(cboEstado);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(labelPrioridad);
            groupBox1.Controls.Add(labelEstado);
            groupBox1.Controls.Add(labelDescripcion);
            groupBox1.Controls.Add(labelId);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(683, 212);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tareas Personales";
            // 
            // labelId
            // 
            labelId.AutoSize = true;
            labelId.Location = new Point(151, 44);
            labelId.Name = "labelId";
            labelId.Size = new Size(17, 15);
            labelId.TabIndex = 0;
            labelId.Text = "Id";
            // 
            // labelDescripcion
            // 
            labelDescripcion.AutoSize = true;
            labelDescripcion.Location = new Point(99, 73);
            labelDescripcion.Name = "labelDescripcion";
            labelDescripcion.Size = new Size(69, 15);
            labelDescripcion.TabIndex = 1;
            labelDescripcion.Text = "Descripcion";
            // 
            // labelEstado
            // 
            labelEstado.AutoSize = true;
            labelEstado.Location = new Point(126, 102);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(42, 15);
            labelEstado.TabIndex = 2;
            labelEstado.Text = "Estado";
            // 
            // labelPrioridad
            // 
            labelPrioridad.AutoSize = true;
            labelPrioridad.Location = new Point(113, 131);
            labelPrioridad.Name = "labelPrioridad";
            labelPrioridad.Size = new Size(55, 15);
            labelPrioridad.TabIndex = 3;
            labelPrioridad.Text = "Prioridad";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(152, 230);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(462, 23);
            txtBuscar.TabIndex = 4;
            // 
            // txtId
            // 
            txtId.Location = new Point(187, 36);
            txtId.Name = "txtId";
            txtId.Size = new Size(294, 23);
            txtId.TabIndex = 5;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(187, 65);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(294, 23);
            txtDescripcion.TabIndex = 6;
            // 
            // cboEstado
            // 
            cboEstado.FormattingEnabled = true;
            cboEstado.Location = new Point(187, 94);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(294, 23);
            cboEstado.TabIndex = 7;
            // 
            // cboPrioridad
            // 
            cboPrioridad.FormattingEnabled = true;
            cboPrioridad.Location = new Point(187, 123);
            cboPrioridad.Name = "cboPrioridad";
            cboPrioridad.Size = new Size(294, 23);
            cboPrioridad.TabIndex = 8;
            // 
            // cboBuscar
            // 
            cboBuscar.FormattingEnabled = true;
            cboBuscar.Location = new Point(12, 230);
            cboBuscar.Name = "cboBuscar";
            cboBuscar.Size = new Size(134, 23);
            cboBuscar.TabIndex = 9;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(620, 229);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 9;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 👈 CONEXIÓN RESTAURADA
            btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(59, 174);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 👈 CONEXIÓN RESTAURADA
            btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(140, 174);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 11;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 👈 CONEXIÓN RESTAURADA
            btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(221, 174);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(75, 23);
            btnBorrar.TabIndex = 12;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            // 👈 CONEXIÓN RESTAURADA
            btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(302, 174);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 👈 CONEXIÓN RESTAURADA
            btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(383, 174);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 14;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 👈 CONEXIÓN RESTAURADA
            btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(593, 174);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 15;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 👈 CONEXIÓN RESTAURADA
            btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FormTareasPersonales
            // 
            ClientSize = new Size(707, 369);
            Controls.Add(btnBuscar);
            Controls.Add(cboBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(groupBox1);
            Controls.Add(dgvTareasPersonales);
            Name = "FormTareasPersonales";
            ((System.ComponentModel.ISupportInitialize)dgvTareasPersonales).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
            // 👈 CONEXIÓN RESTAURADA
            Load += new System.EventHandler(this.FormTareasPersonales_Load);
        }
    }
}