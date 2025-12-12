using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTareas
{
    // Clase Base abstracta. Opcionalmente, puedes hacerla abstracta para 
    // forzar que solo se creen instancias de las clases derivadas.
    public abstract class Tarea
    {
        // 1. Campos
        protected int id;
        protected string descripcion;
        protected DateTime fechaCreacion;
        protected string estado;

        // 2. Propiedades (Uso de modificadores de acceso adecuados, Requisito POO)
        public int Id
        {
            get { return id; }
            // El Id se setea solo al cargar desde la BD, por eso puede ser protected set
            protected set { id = value; }
        }

        // Propiedad con validación básica de string
        public string Descripcion
        {
            get { return descripcion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La descripción de la tarea no puede estar vacía.");
                descripcion = value;
            }
        }

        public DateTime FechaCreacion
        {
            get { return fechaCreacion; }
            // Normalmente solo se establece al crearse, pero lo hacemos setable para simplificar
            set { fechaCreacion = value; }
        }

        public string Estado
        {
            get { return estado; }
            set
            {
                // Validación de los estados permitidos por la base de datos
                if (value != "Pendiente" && value != "En Progreso" && value != "Completada")
                    throw new ArgumentException("Estado inválido. Debe ser 'Pendiente', 'En Progreso' o 'Completada'.");
                estado = value;
            }
        }

        // 3. Constructor
        public Tarea(string descripcion, string estado = "Pendiente")
        {
            this.Descripcion = descripcion;
            this.Estado = estado;
            this.FechaCreacion = DateTime.Now; // Se usa por defecto la fecha actual
        }

        // Constructor para cargar desde la BD (incluye Id y FechaCreacion)
        public Tarea(int id, string descripcion, DateTime fechaCreacion, string estado)
        {
            this.Id = id;
            this.Descripcion = descripcion;
            this.FechaCreacion = fechaCreacion;
            this.Estado = estado;
        }


        // 4. Método Polimórfico (Requisito POO)
        // Usamos 'virtual' para permitir que las clases derivadas lo sobrescriban.
        public virtual string ObtenerDetalles()
        {
            return $"Tarea: {Descripcion} | Estado: {Estado} | Creada: {FechaCreacion.ToShortDateString()}";
        }
    }
}
