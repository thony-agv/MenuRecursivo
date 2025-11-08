using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuRecursivo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Examen Final - 008 Algoritmos");
            Console.WriteLine(" \nUMG 2024");
            Console.WriteLine(" \nBienvenido al sistema. Seleccione una opción:");
            MostrarMenu();
        }

        static void MostrarMenu()
        {
            Console.WriteLine(" 1. Mostrar Nombre Completo");
            Console.WriteLine(" 2. Mostrar Carné");
            Console.WriteLine(" 3. Mostrar DPI");
            Console.WriteLine(" 4. Mostrar Fecha de Nacimiento");
            Console.WriteLine(" 5. Calcular Serie de Fibonacci");
            Console.WriteLine(" 6. Salir");
            Console.Write(" \n Opción: ");

            string opcion = Console.ReadLine();

            if (opcion == "1")
                nombrecompleto();
            else if (opcion == "2")
                carné();
            else if (opcion == "3")
                dpi();
            else if (opcion == "4")
                fechadenacimiento();    
            else if (opcion == "5")
                        CalcularFibonacci();
                    else if (opcion == "6")
                        return;
                    else
                    {
                        Console.WriteLine(" Opción incorrecta");
                        PreguntarContinuar();
                    }
        }
            // preguntar si desea realizar otra operacion :)
        static void PreguntarContinuar()
        {
            Console.Write("\n ¿Desea realizar otra operación? (S/N): ");
            string respuesta = Console.ReadLine();

            if (respuesta.ToLower() == "s" || respuesta.ToLower() == "si")
            {
                MostrarMenu();
            }
            else if (respuesta.ToLower() == "n" || respuesta.ToLower() == "no")
            {
                Console.WriteLine(" ¡Gracias por usar este programa recursivo :) !");
            }
            else
            {
                Console.WriteLine(" Respuesta no valida :(");
                PreguntarContinuar();
            }
        }

       
        static void nombrecompleto()
        {
            Console.WriteLine("Anthony Emmanuel Aguilar Velásquez");
            PreguntarContinuar();
        }
        static void carné()
        {
            Console.WriteLine("1790 - 25 - 26230");
            PreguntarContinuar();
        }
        static void dpi()
        {
            Console.WriteLine("DPI en proceso");
            PreguntarContinuar();
        }
        static void fechadenacimiento()
        {
            Console.WriteLine("16 de Octubre del 2007");
            PreguntarContinuar();
        }

        // 2. Determinar funcion Fibonacci
        static int Fibonacci(int n)
        {
            if (n == 0)
                return 0;
            if (n == 1)
                return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        static void MostrarFibonacci(int terminos, int actual)
        {
            if (actual < terminos)
            {
                Console.Write(Fibonacci(actual) + " ");
                MostrarFibonacci(terminos, actual + 1);
            }
        }

        static void CalcularFibonacci()
        {
            try
            {
                Console.Write("Ingrese un numero entero positivo: ");
                int terminos = int.Parse(Console.ReadLine());

                if (terminos < 0)
                {
                    Console.WriteLine("Error: El número debe ser positivo");
                    CalcularFibonacci();
                    return;
                }

                Console.Write("Serie: ");
                MostrarFibonacci(terminos, 0);
                Console.WriteLine();
            }
            catch (Exception)
            {
                Console.WriteLine("Error: Número no válido");
                CalcularFibonacci();
                return;
            }

            PreguntarContinuar();
        }
    }
}

