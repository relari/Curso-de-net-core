using System;
using System.Collections.Generic;
using System.Text;

namespace Curso_de_net_core
{
    internal class School
    {
        private List<Estudiante> students;

        public School()
        {
            students = new List<Estudiante>();
        }

        public void addStudent(Estudiante estudiante)
        {
            students.Add(estudiante);
        }

        public bool findByName(String name)
        {
            bool found = false;
            int i = 0;
            while (found == false && i < students.Count)
            {
                if (students[i].Nombre.Equals(name))
                {
                    found = true;
                    break;
                }
                else
                { i++; }
            }

            if (found)
            {
                Console.WriteLine($"Name: {students[i].Nombre} \n" +
                    $" Age: {students[i].Edad} \n" +
                    $" Qualification: {students[i].Calificacion}");
                return false;
            }
            else
            {
                return true;
            }
        }

        public List<Estudiante> getStudents()
        {
            return students;
        }
    }
}
