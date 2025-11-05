using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa
{
    public class Program
    {
        //Declaro un arreglo global
        public static int[] valorNumero = new int[0];
        static void Main(string[] args)
        {
            int nuevoNumero;
            char seguir;

            do
            {
                Console.Write("Ingrese un nuevo número: ");
                nuevoNumero = Convert.ToInt32(Console.ReadLine());

                //Llamar al método de insertar valor
                ClaseMenu.InsertarValor(nuevoNumero);

                //Llamar al método para listar el arreglo
                ListaArreglo();

                Console.Write("Desea seguir ingresando mas números [S/N]: ");
                seguir = Convert.ToChar(Console.ReadLine().ToUpper());

            } while (seguir == 'S');
        }

        //Creamos un método para listar el arreglo
        public static void ListaArreglo()
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.Black;
            for (int i = 0; i < valorNumero.Length; i++)
            {
                Console.Write(valorNumero[i] + " | ");
            }
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
