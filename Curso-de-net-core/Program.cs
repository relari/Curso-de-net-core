using System;

namespace Curso_de_net_core
{
    class Program
    {

        readonly int numero3 = 23;
        const int numero4 = 98;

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

            Object[] parametros = { "Renzo", 25, true };

            var program = new Program();
            program.metodo(parametros);
            program.metodo_2("Kevin", 26, true);
            program.metodo_3(31);

            program.metodo_opc("C#", "Renzo", 31);
            program.metodo_opc("Java", "Daniel");
            program.metodo_opc(nombre: "Relari", curso: "Go");
            program.metodo_opc(null, "Kevin", 32);


            //Variables estaticas
            var data = new Conversor();
            //data.velocidad = 3.0;
            Conversor.velocidad = 3.0;
            Conversor.imprimir();
            Conversor.conversor1();
            Conversor.imprimir();

            var estudiante = new Estudiante();
            estudiante.Nombre = "Renzo";
            Console.WriteLine($"El estudiante es: {estudiante.Nombre}");

            var estudiante1 = new Estudiante() { 
                Nombre = "Daniel",
                Edad = 32,
                Calificacion = 50.6,
            };

            var estudiante2 = new Estudiante()
            {
                Nombre = "Kevin",
                Edad = 32,
                Calificacion = 90.0
            };

            var estudiante3 = new Estudiante()
            {
                Nombre = "Alex",
                Edad = 31,
                Calificacion = 85.3
            };

            var school = new School();
            school.addStudent(estudiante);
            school.addStudent(estudiante1);
            school.addStudent(estudiante2);
            school.addStudent(estudiante3);

            bool estudianteIsPresent = false;
            do
            {
                Console.WriteLine("Ingrese el nombre");
                string nombre = Console.ReadLine()?.Trim() ?? string.Empty;
                estudianteIsPresent = school.findByName(nombre);
            } while (estudianteIsPresent);


            Console.ReadKey();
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

        /**
         * 
         * Parametros Opciones Nombrados.
         */
        private void metodo_opc(string? curso, string nombre, int cantidad = 69)
        {
            Console.WriteLine($"El alumno {nombre} tiene el curso {curso} y tiene {cantidad}");
        }

        class Conversor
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
}

