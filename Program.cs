// Realizar un programa que acumule (sume) valores ingresados por teclado hasta ingresar el 9999 
// (no sumar dicho valor, indica que ha finalizado la carga). Imprimir el valor acumulado e informar 
// si dicho valor es cero, mayor a cero o menor a cero.

using System;

namespace n_num_do_while
{
    class Program
    {
        static void Main(string[] args)
        {
            int suma = 0, fin = 9999, num = 0;

            do
            {
                Console.Write("Ingrese un numero entero: ");
                num = int.Parse(Console.ReadLine());
                
                if (num != fin)
                {
                    suma = suma + num;
                }

            } while (num != fin);
            Console.WriteLine($"La suma es: {suma}");
        }
    }
}