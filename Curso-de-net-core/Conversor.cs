using System;
using System.Collections.Generic;
using System.Text;

namespace Curso_de_net_core
{
    internal class Conversor
    {
        public static double velocidad;

        public static void conversor1()
        {
            velocidad += 20;
        }

        public static void conversor2()
        {
            velocidad += 78;
        }

        public static void imprimir()
        {
            Console.WriteLine($"La velocidad es {velocidad}");
        }
    }
}
