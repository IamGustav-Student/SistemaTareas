using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaTareas
{
    // TareaPersonal hereda de Tarea (Cumple con requisito de Herencia)
    public class TareaPersonal : Tarea
    {
        // Atributo extra para TareasPersonales (de la tabla TareasPersonales)
        private string prioridad; // 'Alta', 'Media', 'Baja'

        public string Prioridad
        {
            get { return prioridad; }
            set
            {
                if (value != "Alta" && value != "Media" && value != "Baja")
                    throw new ArgumentException("Prioridad inválida. Debe ser 'Alta', 'Media' o 'Baja'.");
                prioridad = value;
            }
        }

        // Constructor para crear una nueva Tarea Personal
        public TareaPersonal(string descripcion, string prioridad, string estado = "Pendiente")
            : base(descripcion, estado) // Llama al constructor de la clase base Tarea
        {
            this.Prioridad = prioridad;
        }

        // Constructor para cargar desde la BD
        public TareaPersonal(int id, string descripcion, DateTime fechaCreacion, string estado, string prioridad)
            : base(id, descripcion, fechaCreacion, estado)
        {
            this.Prioridad = prioridad;
        }

        // Implementación Polimórfica (Uso de 'override', Requisito POO)
        public override string ObtenerDetalles()
        {
            // Llama al método de la clase base y añade su propia información
            return base.ObtenerDetalles() + $" | Prioridad: {Prioridad}";
        }
    }
}