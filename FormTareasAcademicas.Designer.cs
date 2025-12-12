namespace SistemaTareas
{
    partial class FormTareasAcademicas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // --- Declaración de Variables ---
        private Button btnBuscar;
        private ComboBox cboBuscar;
        private TextBox txtBuscar;
        private GroupBox groupBox1;
        private Button btnSalir;
        private Button btnCancelar;
        private Button btnGuardar;
        private Button btnBorrar;
        private Button btnModificar;
        private Button btnNuevo;
        private ComboBox cboMateria;
        private ComboBox cboEstado;
        private TextBox txtDescripcion;
        private TextBox txtId;
        private Label labelMateria;
        private Label labelEstado;
        private Label labelDescripcion;
        private Label labelId;
        private DataGridView dgvTareasAcademicas;


        // --- Método InitializeComponent() COMPLETO Y CORREGIDO ---
        private void InitializeComponent()
        {
            btnBuscar = new Button();
            cboBuscar = new ComboBox();
            txtBuscar = new TextBox();
            groupBox1 = new GroupBox();
            btnSalir = new Button();
            btnCancelar = new Button();
            btnGuardar = new Button();
            btnBorrar = new Button();
            btnModificar = new Button();
            btnNuevo = new Button();
            cboMateria = new ComboBox();
            cboEstado = new ComboBox();
            txtDescripcion = new TextBox();
            txtId = new TextBox();
            labelMateria = new Label();
            labelEstado = new Label();
            labelDescripcion = new Label();
            labelId = new Label();
            dgvTareasAcademicas = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTareasAcademicas).BeginInit();
            SuspendLayout();
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(620, 229);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 13;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 🎯 Conexión de evento
            btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // cboBuscar
            // 
            cboBuscar.FormattingEnabled = true;
            cboBuscar.Location = new Point(12, 230);
            cboBuscar.Name = "cboBuscar";
            cboBuscar.Size = new Size(134, 23);
            cboBuscar.TabIndex = 14;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(152, 230);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(462, 23);
            txtBuscar.TabIndex = 12;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSalir);
            groupBox1.Controls.Add(btnCancelar);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Controls.Add(btnBorrar);
            groupBox1.Controls.Add(btnModificar);
            groupBox1.Controls.Add(btnNuevo);
            groupBox1.Controls.Add(cboMateria);
            groupBox1.Controls.Add(cboEstado);
            groupBox1.Controls.Add(txtDescripcion);
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(labelMateria);
            groupBox1.Controls.Add(labelEstado);
            groupBox1.Controls.Add(labelDescripcion);
            groupBox1.Controls.Add(labelId);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(683, 212);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tareas  Académicas";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(593, 174);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 15;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 🎯 Conexión de evento
            btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(383, 174);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 14;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 🎯 Conexión de evento
            btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(302, 174);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 🎯 Conexión de evento
            btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(221, 174);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(75, 23);
            btnBorrar.TabIndex = 12;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            // 🎯 Conexión de evento
            btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(140, 174);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 11;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            // 🎯 Conexión de evento
            btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(59, 174);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 🎯 Conexión de evento
            btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // cboMateria
            // 
            cboMateria.FormattingEnabled = true;
            cboMateria.Location = new Point(187, 123);
            cboMateria.Name = "cboMateria";
            cboMateria.Size = new Size(294, 23);
            cboMateria.TabIndex = 8;
            // 
            // cboEstado
            // 
            cboEstado.FormattingEnabled = true;
            cboEstado.Location = new Point(187, 94);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(294, 23);
            cboEstado.TabIndex = 7;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(187, 65);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(294, 23);
            txtDescripcion.TabIndex = 6;
            // 
            // txtId
            // 
            txtId.Location = new Point(187, 36);
            txtId.Name = "txtId";
            txtId.Size = new Size(294, 23);
            txtId.TabIndex = 5;
            // 
            // labelMateria
            // 
            labelMateria.AutoSize = true;
            labelMateria.Location = new Point(113, 131);
            labelMateria.Name = "labelMateria";
            labelMateria.Size = new Size(47, 15);
            labelMateria.TabIndex = 3;
            labelMateria.Text = "Materia";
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
            // labelDescripcion
            // 
            labelDescripcion.AutoSize = true;
            labelDescripcion.Location = new Point(99, 73);
            labelDescripcion.Name = "labelDescripcion";
            labelDescripcion.Size = new Size(69, 15);
            labelDescripcion.TabIndex = 1;
            labelDescripcion.Text = "Descripcion";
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
            // dgvTareasAcademicas
            // 
            dgvTareasAcademicas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTareasAcademicas.Location = new Point(12, 262);
            dgvTareasAcademicas.Name = "dgvTareasAcademicas";
            dgvTareasAcademicas.Size = new Size(683, 95);
            dgvTareasAcademicas.TabIndex = 10;
            // 🎯 Conexión de evento
            dgvTareasAcademicas.SelectionChanged += new System.EventHandler(this.dgvTareasAcademicas_SelectionChanged);
            // 
            // FormTareasAcademicas
            // 
            ClientSize = new Size(715, 377);
            Controls.Add(btnBuscar);
            Controls.Add(cboBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(groupBox1);
            Controls.Add(dgvTareasAcademicas);
            Name = "FormTareasAcademicas";
            // 🎯 Conexión de evento
            Load += new System.EventHandler(this.FrmTareasAcademicas_Load);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTareasAcademicas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}