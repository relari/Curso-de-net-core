using System;

namespace Curso_de_net_core
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int year = 2026;

            Console.WriteLine("Hello, World! " + year);

            Console.WriteLine("Hello, World! {0}", year);

            int month = Convert.ToInt16("12");
            Console.WriteLine("Mount {0}", month);

            double price = 15.8;
            Console.WriteLine("Price {0}", price);

            string names = "Renzo Lavado";
            Console.WriteLine("Hello, {0}", names);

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

            Console.ReadLine();
        }
    }
}

