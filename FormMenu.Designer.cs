namespace SistemaTareas
{
    // La palabra clave 'partial' es clave para que trabaje con el archivo de Lógica
    partial class FormMenu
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnTareasAcademicas = new System.Windows.Forms.Button();
            this.btnTareasPersonales = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSalir);
            this.groupBox1.Controls.Add(this.btnTareasAcademicas);
            this.groupBox1.Controls.Add(this.btnTareasPersonales);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(387, 237);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "MENU";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(306, 210);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 21);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            // VINCUACIÓN CORREGIDA
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnTareasAcademicas
            // 
            this.btnTareasAcademicas.Location = new System.Drawing.Point(210, 95);
            this.btnTareasAcademicas.Name = "btnTareasAcademicas";
            this.btnTareasAcademicas.Size = new System.Drawing.Size(117, 54);
            this.btnTareasAcademicas.TabIndex = 1;
            this.btnTareasAcademicas.Text = "Tareas Académicas";
            this.btnTareasAcademicas.UseVisualStyleBackColor = true;
            // VINCULACIÓN CORREGIDA
            this.btnTareasAcademicas.Click += new System.EventHandler(this.btnTareasAcademicas_Click);
            // 
            // btnTareasPersonales
            // 
            this.btnTareasPersonales.Location = new System.Drawing.Point(47, 95);
            this.btnTareasPersonales.Name = "btnTareasPersonales";
            this.btnTareasPersonales.Size = new System.Drawing.Size(117, 54);
            this.btnTareasPersonales.TabIndex = 0;
            this.btnTareasPersonales.Text = "Tareas Personales";
            this.btnTareasPersonales.UseVisualStyleBackColor = true;
            // VINCULACIÓN CORREGIDA
            this.btnTareasPersonales.Click += new System.EventHandler(this.btnTareasPersonales_Click);
            // 
            // FormMenu
            // 
            this.ClientSize = new System.Drawing.Size(411, 261);
            this.Controls.Add(this.groupBox1);
            this.Name = "FormMenu";
            this.Text = "Menú Principal";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnTareasAcademicas;
        private System.Windows.Forms.Button btnTareasPersonales;
        private System.Windows.Forms.Button btnSalir;
    }
}