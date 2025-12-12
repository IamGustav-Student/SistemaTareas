using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SistemaTareas
{
    public partial class FormTareasPersonales : Form
    {
        // 🎯 Variable de estado: -1=Inicial, 0=Nuevo, 1=Modificar
        private int TipoProceso = -1;

        // 🚨 Instancia del ErrorProvider
        private ErrorProvider errorProvider1 = new ErrorProvider();

        public FormTareasPersonales()
        {
            // Llama a InitializeComponent(), que está en el archivo Designer.cs
            InitializeComponent();

            // Configuración inicial de la grilla
            dgvTareasPersonales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTareasPersonales.AllowUserToAddRows = false;
            dgvTareasPersonales.ReadOnly = true;
            txtId.ReadOnly = true;
        }

        // Handler del evento Load del formulario
        private void FormTareasPersonales_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarCombosBusqueda();
            CargarDatos();
            HabilitarBotones();
            DeshabilitarControles();
            LlenarControles();
        }

        // --- FUNCIONES CORE (CRUD) ---

        // Función centralizada para ejecutar cualquier consulta de búsqueda
        private void EjecutarBusqueda(string textoBuscar, string opcion)
        {
            try
            {
                // Asumiendo que 'Conexion.ObtenerConexion()' devuelve una conexión abierta.
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string query = @"
                        SELECT
                            T.Id,
                            T.Descripcion,
                            T.FechaCreacion,
                            T.Estado,
                            TP.Prioridad
                        FROM Tarea T
                        INNER JOIN TareasPersonales TP ON T.Id = TP.IdTarea ";

                    if (opcion == "Descripción" && !string.IsNullOrWhiteSpace(textoBuscar))
                    {
                        query += "WHERE T.Descripcion LIKE @TextoBuscar";
                    }
                    else if (opcion == "Prioridad" && !string.IsNullOrWhiteSpace(textoBuscar))
                    {
                        query += "WHERE TP.Prioridad LIKE @TextoBuscar";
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

                    dgvTareasPersonales.DataSource = dt;

                    if (dgvTareasPersonales.Columns.Contains("IdTarea")) dgvTareasPersonales.Columns["IdTarea"].Visible = false;
                    if (dgvTareasPersonales.Columns.Contains("FechaCreacion")) dgvTareasPersonales.Columns["FechaCreacion"].HeaderText = "Fecha Creación";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos/buscar: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuardarDatosPersonal()
        {
            TareaPersonal nuevaTarea;
            try
            {
                // Usa el constructor de TareaPersonal que llama al constructor de Tarea
                nuevaTarea = new TareaPersonal(
                    descripcion: txtDescripcion.Text.Trim(),
                    prioridad: cboPrioridad.Text,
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

                    // 2. INSERT en TareasPersonales DERIVADA
                    string queryDerivada = "INSERT INTO TareasPersonales (IdTarea, Prioridad) VALUES (@IdTarea, @Prioridad)";
                    SqlCommand cmdDerivada = new SqlCommand(queryDerivada, con, transaction);
                    cmdDerivada.Parameters.AddWithValue("@IdTarea", idGenerado);
                    cmdDerivada.Parameters.AddWithValue("@Prioridad", nuevaTarea.Prioridad);

                    cmdDerivada.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Tarea Personal cargada exitosamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error al guardar: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ModificarDatosPersonal()
        {
            int idTarea = Convert.ToInt32(txtId.Text);

            TareaPersonal tareaModificada;
            try
            {
                tareaModificada = new TareaPersonal(
                    descripcion: txtDescripcion.Text.Trim(),
                    prioridad: cboPrioridad.Text,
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

                    // 2. UPDATE en TareasPersonales DERIVADA
                    string queryDerivada = "UPDATE TareasPersonales SET Prioridad=@Prioridad WHERE IdTarea=@IdTarea";
                    SqlCommand cmdDerivada = new SqlCommand(queryDerivada, con, transaction);
                    cmdDerivada.Parameters.AddWithValue("@IdTarea", idTarea);
                    cmdDerivada.Parameters.AddWithValue("@Prioridad", tareaModificada.Prioridad);
                    cmdDerivada.ExecuteNonQuery();

                    transaction.Commit();
                    MessageBox.Show("Tarea Personal modificada exitosamente!");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error al modificar: " + ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BorrarPersonal()
        {
            try
            {
                int idTarea = Convert.ToInt32(dgvTareasPersonales.CurrentRow.Cells["Id"].Value.ToString());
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


        // --- FUNCIONES AUXILIARES ---

        private void CargarCombos()
        {
            cboEstado.Items.Clear();
            cboEstado.Items.Add("Pendiente");
            cboEstado.Items.Add("En Progreso");
            cboEstado.Items.Add("Completada");
            cboEstado.SelectedIndex = 0;

            cboPrioridad.Items.Clear();
            cboPrioridad.Items.Add("Alta");
            cboPrioridad.Items.Add("Media");
            cboPrioridad.Items.Add("Baja");
            cboPrioridad.SelectedIndex = 1;
        }

        private void CargarCombosBusqueda()
        {
            cboBuscar.Items.Clear();
            cboBuscar.Items.Add("Todos");
            cboBuscar.Items.Add("Descripción");
            cboBuscar.Items.Add("Prioridad");
            cboBuscar.SelectedIndex = 0;
        }

        private void CargarDatos()
        {
            EjecutarBusqueda(string.Empty, "Todos");
        }

        private void LlenarControles()
        {
            if (dgvTareasPersonales.SelectedRows.Count == 0 || TipoProceso != -1)
            {
                LimpiarControles();
                return;
            }

            if (dgvTareasPersonales.CurrentRow == null) return;

            try
            {
                DataGridViewRow row = dgvTareasPersonales.CurrentRow;
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtDescripcion.Text = row.Cells["Descripcion"].Value.ToString();
                cboEstado.SelectedItem = row.Cells["Estado"].Value.ToString();
                cboPrioridad.SelectedItem = row.Cells["Prioridad"].Value.ToString();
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
            cboPrioridad.SelectedIndex = 1;
            errorProvider1.Clear();
        }

        private void HabilitarControles()
        {
            txtDescripcion.Enabled = true;
            cboEstado.Enabled = true;
            cboPrioridad.Enabled = true;
        }

        private void DeshabilitarControles()
        {
            txtDescripcion.Enabled = false;
            cboEstado.Enabled = false;
            cboPrioridad.Enabled = false;
        }

        private void HabilitarBotones()
        {
            bool hayFilas = dgvTareasPersonales.SelectedRows.Count > 0;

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
            if (cboPrioridad.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboPrioridad, "Seleccione una prioridad");
                invalido = true;
            }

            return !invalido;
        }

        // --- HANDLERS DE EVENTOS (Métodos llamados por InitializeComponent) ---

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            this.TipoProceso = 0;
            DeshabilitarBotones();
            HabilitarControles();
            LimpiarControles();
            txtDescripcion.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvTareasPersonales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una tarea para modificar.");
                return;
            }
            this.TipoProceso = 1;
            DeshabilitarBotones();
            HabilitarControles();
            txtDescripcion.Focus();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (dgvTareasPersonales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una tarea para borrar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Estás seguro de que quieres eliminar esta Tarea Personal?", "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                BorrarPersonal();
                CargarDatos();
                HabilitarBotones();
                DeshabilitarControles();
                LlenarControles();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!EsValido())
            {
                return;
            }

            if (TipoProceso == 0)
            {
                GuardarDatosPersonal();
            }
            else if (TipoProceso == 1)
            {
                ModificarDatosPersonal();
            }

            CargarDatos();
            HabilitarBotones();
            DeshabilitarControles();
            LlenarControles();
            this.TipoProceso = -1;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            HabilitarBotones();
            DeshabilitarControles();
            CargarDatos();
            LlenarControles();
            this.TipoProceso = -1;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvTareasPersonales_SelectionChanged(object sender, EventArgs e)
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
    }
}