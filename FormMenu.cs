// Importa el espacio de nombres base para tipos de datos fundamentales y el manejo de excepciones.
using System;
// Importa el espacio de nombres que contiene clases para crear interfaces de usuario de Windows (formularios, controles, etc.).
using System.Windows.Forms;
// Importa el espacio de nombres para el acceso a datos de SQL Server (se incluye por si se usa en otros formularios).
using Microsoft.Data.SqlClient;

// Define el espacio de nombres principal del proyecto.
namespace SistemaTareas
{
    public partial class FormMenu : Form
    {
        #region CONSTRUCTOR
        public FormMenu()
        {
            InitializeComponent();
        }

        #endregion

        #region MANEJADORES DE EVENTOS 

        private void btnTareasPersonales_Click(object sender, EventArgs e)
        {
            // Abre el CRUD para Tareas Personales
            FormTareasPersonales frm = new FormTareasPersonales();
            frm.ShowDialog();
        }

        private void btnTareasAcademicas_Click(object sender, EventArgs e)
        {
            // Abre el CRUD para Tareas Académicas
            FormTareasAcademicas frm = new FormTareasAcademicas();
            frm.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Cierra toda la aplicación
            Application.Exit();
        }

        #endregion
    }
}