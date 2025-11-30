using System;

namespace Calculadora
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CALCULADORA ===");
            Console.WriteLine();

            double operador1 = SolicitarOperadorPositivo("Introduce el primer operador: ");
            double operador2 = SolicitarOperadorPositivo("Introduce el segundo operador: ");

            bool continuar = true;
            
            while (continuar)
            {
                Console.WriteLine("\n--- MENÚ DE OPERACIONES ---");
                Console.WriteLine("1. Suma");
                Console.WriteLine("2. Resta");
                Console.WriteLine("3. Multiplicación");
                Console.WriteLine("4. División");
                Console.WriteLine("5. Salir");
                Console.Write("\nSelecciona una opción: ");
                
                string opcion = Console.ReadLine();
                
                switch (opcion)
                {
                    case "1":
                        Suma(operador1, operador2);
                        break;
                    case "2":
                        Resta(operador1, operador2);
                        break;
                    case "3":
                        Multiplicacion(operador1, operador2);
                        break;
                    case "4":
                        Division(operador1, operador2);
                        break;
                    case "5":
                        Console.WriteLine("\n¡Hasta pronto!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Por favor, selecciona una opción del 1 al 5.");
                        break;
                }
            }
        }

        static double SolicitarOperadorPositivo(string mensaje)
        {
            double numero;
            bool esValido = false;
            
            do
            {
                Console.Write(mensaje);
                string entrada = Console.ReadLine();
                
                if (double.TryParse(entrada, out numero))
                {
                    if (numero >= 0)
                    {
                        esValido = true;
                    }
                    else
                    {
                        Console.WriteLine("Error: El número debe ser positivo (0 o mayor). Inténtalo de nuevo.");
                    }
                }
                else
                {
                    Console.WriteLine("Error: Debes introducir un número válido. Inténtalo de nuevo.");
                }
                
            } while (!esValido);
            
            return numero;
        }

        static void Suma(double op1, double op2)
        {
            double resultado = op1 + op2;
            Console.WriteLine($"\nResultado: {op1} + {op2} = {resultado}");
        }
        
        static void Resta(double op1, double op2)
        {
            double resultado = op1 - op2;
            Console.WriteLine($"\nResultado: {op1} - {op2} = {resultado}");
        }
        
        static void Multiplicacion(double op1, double op2)
        {
            double resultado = op1 * op2;
            Console.WriteLine($"\nResultado: {op1} × {op2} = {resultado}");
        }

        static void Division(double op1, double op2)
        {
            if (op2 == 0)
            {
                Console.WriteLine("\nError: No se puede dividir entre cero.");
            }
            else
            {
                double resultado = op1 / op2;
                Console.WriteLine($"\nResultado: {op1} ÷ {op2} = {resultado}");
            }
        }
    }
}