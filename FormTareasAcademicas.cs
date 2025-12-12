using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace SistemaTareas
{
    public partial class FormTareasAcademicas : Form
    {
        #region CAMPOS Y PROPIEDADES

        // -1=Inicial/Visualización, 0=Nuevo, 1=Modificar
        private int TipoProceso = -1;
        private ErrorProvider errorProvider1 = new ErrorProvider();

        // Simulación de la lista de materias disponibles
        private List<string> MateriasDisponibles = new List<string>
        {
            "Matemáticas",
            "Historia",
            "Programación",
            "Literatura",
            "Física"
        };

        #endregion

        #region CONSTRUCTOR Y CARGA INICIAL

        public FormTareasAcademicas()
        {
            InitializeComponent();

            // Configuración inicial del DataGridView y controles
            dgvTareasAcademicas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTareasAcademicas.AllowUserToAddRows = false;
            dgvTareasAcademicas.ReadOnly = true;
            txtId.ReadOnly = true;
        }

        private void FrmTareasAcademicas_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarCombosBusqueda();
            CargarDatos();
            HabilitarBotones();
            DeshabilitarControles();
            LlenarControles();
        }

        #endregion

        #region FUNCIONES DE CARGA Y BÚSQUEDA

        private void CargarCombos()
        {
            // Carga ComboBox de Estado
            cboEstado.Items.Clear();
            cboEstado.Items.Add("Pendiente");
            cboEstado.Items.Add("En Progreso");
            cboEstado.Items.Add("Completada");
            cboEstado.SelectedIndex = 0;

            // Carga ComboBox de Materia
            cboMateria.Items.Clear();
            foreach (string materia in MateriasDisponibles)
            {
                cboMateria.Items.Add(materia);
            }
            cboMateria.SelectedIndex = 0;
        }

        private void CargarCombosBusqueda()
        {
            cboBuscar.Items.Clear();
            cboBuscar.Items.Add("Todos");
            cboBuscar.Items.Add("Descripción");
            cboBuscar.Items.Add("Materia");
            cboBuscar.SelectedIndex = 0;
        }

        private void CargarDatos()
        {
            EjecutarBusqueda(string.Empty, "Todos");
        }

        private void EjecutarBusqueda(string textoBuscar, string opcion)
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string query = @"
                        SELECT
                            T.Id, T.Descripcion, T.FechaCreacion, T.Estado, TA.Materia
                        FROM Tarea T
                        INNER JOIN TareasAcademicas TA ON T.Id = TA.IdTarea ";

                    if (opcion == "Descripción" && !string.IsNullOrWhiteSpace(textoBuscar))
                    {
                        query += "WHERE T.Descripcion LIKE @TextoBuscar";
                    }
                    else if (opcion == "Materia" && !string.IsNullOrWhiteSpace(textoBuscar))
                    {
                        query += "WHERE TA.Materia LIKE @TextoBuscar";
                    }

                    query += " ORDER BY T.Id DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    if (opcion != "Todos" && !string.IsNullOrWhiteSpace(textoBuscar))
                    {
                        cmd.Parameters.AddWithValue("@TextoBuscar", "%" + textoBuscar + "%");
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTareasAcademicas.DataSource = dt;

                    // Ajuste de columnas
                    if (dgvTareasAcademicas.Columns.Contains("IdTarea")) dgvTareasAcademicas.Columns["IdTarea"].Visible = false;
                    dgvTareasAcademicas.Columns["FechaCreacion"].HeaderText = "Fecha Creación";
                    dgvTareasAcademicas.Columns["Materia"].HeaderText = "Materia";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos/buscar: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region FUNCIONES CORE (CRUD)

        private void GuardarDatosAcademica()
        {
            TareaAcademica nuevaTarea;
            try
            {
                nuevaTarea = new TareaAcademica(
                   descripcion: txtDescripcion.Text.Trim(),
                   materia: cboMateria.Text,
                   estado: cboEstado.Text
                );
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                SqlTransaction transaction = con.BeginTransaction();
                int idGenerado = 0;

                try
                {
                    // 1. INSERT en Tarea BASE
                    string queryBase = "INSERT INTO Tarea (Descripcion, Estado) VALUES (@Descripcion, @Estado); SELECT SCOPE_IDENTITY();";
                    SqlCommand cmdBase = new SqlCommand(queryBase, con, transaction);
                    cmdBase.Parameters.AddWithValue("@Descripcion", nuevaTarea.Descripcion);
                    cmdBase.Parameters.AddWithValue("@Estado", nuevaTarea.Estado);
                    idGenerado = Convert.ToInt32(cmdBase.ExecuteScalar());

                    // 2. INSERT en TareasAcademicas DERIVADA
                    string queryDerivada = "INSERT INTO TareasAcademicas (IdTarea, Materia) VALUES (@IdTarea, @Materia)";
                    SqlCommand cmdDerivada = new SqlCommand(queryDerivada, con, transaction);
                    cmdDerivada.Parameters.AddWithValue("@IdTarea", idGenerado);
                    cmdDerivada.Parameters.AddWithValue("@Materia", nuevaTarea.Materia);

                    cmdDerivada.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Tarea Académica cargada exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error al guardar: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ModificarDatosAcademica()
        {
            int idTarea = Convert.ToInt32(txtId.Text);
            TareaAcademica tareaModificada;

            try
            {
                tareaModificada = new TareaAcademica(
                   descripcion: txtDescripcion.Text.Trim(),
                   materia: cboMateria.Text,
                   estado: cboEstado.Text
                );
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                SqlTransaction transaction = con.BeginTransaction();
                try
                {
                    // 1. UPDATE en Tarea BASE
                    string queryBase = "UPDATE Tarea SET Descripcion=@Descripcion, Estado=@Estado WHERE Id=@IdTarea";
                    SqlCommand cmdBase = new SqlCommand(queryBase, con, transaction);
                    cmdBase.Parameters.AddWithValue("@IdTarea", idTarea);
                    cmdBase.Parameters.AddWithValue("@Descripcion", tareaModificada.Descripcion);
                    cmdBase.Parameters.AddWithValue("@Estado", tareaModificada.Estado);
                    cmdBase.ExecuteNonQuery();

                    // 2. UPDATE en TareasAcademicas DERIVADA
                    string queryDerivada = "UPDATE TareasAcademicas SET Materia=@Materia WHERE IdTarea=@IdTarea";
                    SqlCommand cmdDerivada = new SqlCommand(queryDerivada, con, transaction);
                    cmdDerivada.Parameters.AddWithValue("@IdTarea", idTarea);
                    cmdDerivada.Parameters.AddWithValue("@Materia", tareaModificada.Materia);
                    cmdDerivada.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Tarea Académica modificada exitosamente!");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error al modificar: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BorrarAcademica()
        {
            try
            {
                int idTarea = Convert.ToInt32(dgvTareasAcademicas.CurrentRow.Cells["Id"].Value.ToString());
                // Se asume FKs ON DELETE CASCADE para borrar la base y la derivada a la vez.
                string query = "DELETE FROM Tarea WHERE Id=@IdTarea";

                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@IdTarea", idTarea);
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Se Borró exitosamente!");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la tarea para borrar.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al borrar. Asegúrate de haber seleccionado una fila. Detalle: " + ex.Message);
            }
        }

        #endregion

        #region FUNCIONES UI Y VALIDACIÓN

        private void LlenarControles()
        {
            if (dgvTareasAcademicas.SelectedRows.Count == 0 || TipoProceso != -1)
            {
                LimpiarControles();
                return;
            }

            if (dgvTareasAcademicas.CurrentRow == null) return;

            try
            {
                DataGridViewRow row = dgvTareasAcademicas.CurrentRow;
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtDescripcion.Text = row.Cells["Descripcion"].Value.ToString();
                cboEstado.SelectedItem = row.Cells["Estado"].Value.ToString();
                cboMateria.SelectedItem = row.Cells["Materia"].Value.ToString();
            }
            catch (Exception)
            {
                LimpiarControles();
            }
        }

        private void LimpiarControles()
        {
            txtId.Clear();
            txtDescripcion.Clear();
            cboEstado.SelectedIndex = 0;
            cboMateria.SelectedIndex = 0;
            errorProvider1.Clear();
        }

        private void HabilitarControles()
        {
            txtDescripcion.Enabled = true;
            cboEstado.Enabled = true;
            cboMateria.Enabled = true;
        }

        private void DeshabilitarControles()
        {
            txtDescripcion.Enabled = false;
            cboEstado.Enabled = false;
            cboMateria.Enabled = false;
        }

        private void HabilitarBotones()
        {
            bool hayFilas = dgvTareasAcademicas.SelectedRows.Count > 0;

            btnNuevo.Enabled = true;
            btnModificar.Enabled = hayFilas;
            btnBorrar.Enabled = hayFilas;
            btnSalir.Enabled = true;
            btnGuardar.Enabled = false;
            btnCancelar.Enabled = false;
        }

        private void DeshabilitarBotones()
        {
            btnNuevo.Enabled = false;
            btnModificar.Enabled = false;
            btnBorrar.Enabled = false;
            btnSalir.Enabled = false;
            btnGuardar.Enabled = true;
            btnCancelar.Enabled = true;
        }

        private bool EsValido()
        {
            errorProvider1.Clear();
            bool invalido = false;

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errorProvider1.SetError(txtDescripcion, "La descripción es requerida");
                invalido = true;
            }
            if (cboEstado.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboEstado, "Seleccione un estado");
                invalido = true;
            }
            if (cboMateria.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboMateria, "Seleccione una materia");
                invalido = true;
            }

            return !invalido;
        }

        #endregion

        #region MANEJADORES DE EVENTOS (Event Handlers)

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.TipoProceso = 0; // Modo Nuevo
            DeshabilitarBotones();
            HabilitarControles();
            LimpiarControles();
            txtDescripcion.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvTareasAcademicas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una tarea para modificar.");
                return;
            }
            this.TipoProceso = 1; // Modo Modificar
            DeshabilitarBotones();
            HabilitarControles();
            txtDescripcion.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dgvTareasAcademicas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una tarea para borrar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Estás seguro de que quieres eliminar esta Tarea Académica?", "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                BorrarAcademica();
                CargarDatos();
                HabilitarBotones();
                DeshabilitarControles();
                LlenarControles();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsValido()) return;

            errorProvider1.Clear();

            if (TipoProceso == 0) // Nuevo
            {
                GuardarDatosAcademica();
            }
            else if (TipoProceso == 1) // Modificar
            {
                ModificarDatosAcademica();
            }

            CargarDatos();
            HabilitarBotones();
            DeshabilitarControles();
            LlenarControles();
            this.TipoProceso = -1; // Vuelve a estado Inicial
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            HabilitarBotones();
            DeshabilitarControles();
            CargarDatos();
            LlenarControles();
            this.TipoProceso = -1; // Vuelve a estado Inicial
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTareasAcademicas_SelectionChanged(object sender, EventArgs e)
        {
            if (TipoProceso == -1)
            {
                LlenarControles();
            }
            HabilitarBotones();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string opcion = cboBuscar.Text;
            string textoBuscar = txtBuscar.Text.Trim();

            if (opcion == "Todos" || string.IsNullOrEmpty(textoBuscar))
            {
                EjecutarBusqueda(string.Empty, "Todos");
            }
            else
            {
                EjecutarBusqueda(textoBuscar, opcion);
            }
        }

        #endregion
    }
}