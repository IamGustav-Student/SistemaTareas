using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace SistemaTareas
{
    public static class Conexion
    {
        private static string cadena = "Server=ROSELEN;Database=DB_Tareas;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion()
        {
            try
            {
                SqlConnection con = new SqlConnection(cadena);
                con.Open();
                return con;
            }
            catch (Exception ex)
            {
                // Este manejador de errores evita que la aplicación se caiga si la conexión falla.
                MessageBox.Show("Error al conectar a la Base de Datos. Detalles: " + ex.Message,
                                "Error Crítico de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; // Devuelve null si no puede establecer la conexión
            }
        }
    }
}