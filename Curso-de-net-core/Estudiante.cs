using System;
using System.Collections.Generic;
using System.Text;

namespace Curso_de_net_core
{
    internal class Estudiante
    {
        // public String nombre { get; set; } = "Renzo";

        private String nombre;

        public String Nombre
        {
            // get { return nombre; }
            get => nombre;
            set { nombre = value; }
        }

        public int Edad { get; set; }

        public double Calificacion { get; set; }

        public override string ToString()
        {
            return $"Name: {Nombre}, Age: {Edad}, Qualification: {Calificacion}";
        }
    }
}
