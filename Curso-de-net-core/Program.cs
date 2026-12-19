using System;
using System.Xml.Linq;

namespace Curso_de_net_core
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int year = 2026;

            Console.WriteLine("Year " + year);

            Console.WriteLine("Year {0}", year);

            int month = Convert.ToInt16("12");
            Console.WriteLine("Mount {0}", month);

            double price = 15.8;
            Console.WriteLine("Price {0}", price);

            string name = "Renzo Lavado";
            Console.WriteLine("Hello, {0}", name);

            Console.WriteLine($"Hello, {name}");

            decimal decimals = 2.07M;
            Console.WriteLine("Decimals = {0}", decimals);

            bool valor = true;
            Console.WriteLine("Estatus = {0}", valor);

            char letra = 'A';
            Console.WriteLine("Letra = {0}", letra);

            // SUMA

            int numero1 = 3;
            int numero2 = 6;

            var suma = numero1 + numero2;
            Console.WriteLine("suma = {0}", suma);

            var multiplicar = numero1 * numero2;
            Console.WriteLine("multiplicacion = {0}", multiplicar);

            // Condicionales.

            if (valor)
            {
                Console.WriteLine("La condicion es verdadera.");
            }

            if (numero1 == numero2)
            {
                Console.WriteLine("El numero 1 y 2 son iguales.");
            }

            if (numero1 > numero2)
            {
                Console.WriteLine("El numero 1 es mayor");
            }
            else
            {
                Console.WriteLine("El numero 2 es mayor");
            }

            Object[] parametros = {"Renzo", 25, true};

            var program = new Program();
            program.metodo(parametros);
            program.metodo_2("Kevin", 26, true);
            program.metodo_3(31);

            Console.ReadLine();
        }

        private void metodo(Object[] parametros)
        {
            String nombre = (string) parametros[0];
            int edad = (int) parametros[1];
            bool valor = (bool) parametros[2];

            funcion();
            Console.WriteLine(suma());

            void funcion()
            {
                Console.WriteLine($"El nombre {nombre} tiene {edad} anios y está {valor}");
            }

            int suma() => edad + 10;

        }

        private void metodo_2(params object[] parametros)
        {
            String nombre = (string) parametros[0];
            int edad = (int) parametros[1];
            bool valor = (bool) parametros[2];

            metodo(parametros);
        }

        private void metodo_3(in int edad)
        {
            // edad = 18;
            Console.WriteLine($"La edad es, {edad}");
        }
    }
}

