// Importa el espacio de nombres necesario para trabajar con la base de datos SQL Server.
using Microsoft.Data.SqlClient;
// Importa el espacio de nombres de la aplicación actual, que contiene la clase Conexion (asumida) y FormLogin.
using SistemaTareas;
// Importa el espacio de nombres base para tipos de datos fundamentales y el manejo de excepciones.
using System;
// Importa el espacio de nombres que contiene clases para crear interfaces de usuario de Windows (formularios, controles, etc.).
using System.Windows.Forms;

// Define el espacio de nombres principal del proyecto.
namespace SistemaTareas
{
    public partial class FormLogin : Form
    {
        #region CONSTRUCTOR Y CARGA INICIAL

        // Constructor de la clase. Inicializa componentes y configura la caja de contraseña.
        public FormLogin()
        {
            InitializeComponent();
            // Configura el control 'txtContraseña' para ocultar la entrada del usuario.
            txtContraseña.UseSystemPasswordChar = true;
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            // Lógica de carga del formulario si es necesaria
        }

        #endregion

        #region FUNCIONES (Login)

        // Método principal para intentar autenticar al usuario contra la base de datos.
        private void Login()
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    // Consulta SQL segura usando parámetros para prevenir inyección SQL.
                    string query = "SELECT COUNT(*) FROM Usuario WHERE usuario=@usuario AND contrasena=@contrasena";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                    cmd.Parameters.AddWithValue("@contrasena", txtContraseña.Text.Trim());

                    int count = (int)cmd.ExecuteScalar();

                    if (count == 1)
                    {
                        MessageBox.Show("Login exitoso");
                        // Abre el formulario principal del menú
                        FormMenu form = new FormMenu();
                        form.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos", "Login Fallido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar o autenticar: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        #endregion

        #region VALIDACIONES

        // Valida si los campos de usuario y contraseña están vacíos.
        // return : True si alguno de los campos está vacío; False en caso contrario.
        private bool Estavacio()
        {
            if (String.IsNullOrWhiteSpace(txtUsuario.Text) || String.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Por favor, completá ambos campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            return false;
        }

        #endregion

        #region MANEJADORES DE EVENTOS (Event Handlers)

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!Estavacio())
            {
                Login();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}