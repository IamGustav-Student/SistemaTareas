using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTareas
{
    // TareaAcademica hereda de Tarea (Cumple con requisito de Herencia)
    public class TareaAcademica : Tarea
    {
        // Atributo extra para TareasAcademicas (de la tabla TareasAcademicas)
        private string materia;

        public string Materia
        {
            get { return materia; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La materia no puede estar vacía.");
                materia = value;
            }
        }

        // Constructor para crear una nueva Tarea Académica
        public TareaAcademica(string descripcion, string materia, string estado = "Pendiente")
            : base(descripcion, estado) // Llama al constructor de la clase base Tarea
        {
            this.Materia = materia;
        }

        // Constructor para cargar desde la BD
        public TareaAcademica(int id, string descripcion, DateTime fechaCreacion, string estado, string materia)
            : base(id, descripcion, fechaCreacion, estado)
        {
            this.Materia = materia;
        }

        // Implementación Polimórfica (Uso de 'override', Requisito POO)
        public override string ObtenerDetalles()
        {
            // Llama al método de la clase base y añade su propia información
            return base.ObtenerDetalles() + $" | Materia: {Materia}";
        }
    }
}
