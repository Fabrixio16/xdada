using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA12_INSERTA_VALOR_DESPLAZA_DERECHA
{
    internal class Program
    {
        public static int[] valorNumero = { 10, 20 , 30, 40 };
        static void Main(string[] args)
        {
            ListaArreglo();

            //Cambiamos el tamaño de arreglo

            Array.Resize(ref valorNumero, valorNumero.Length + 1);

            for (int i = (valorNumero.Length - 1); i >= 0; i--)
            {

            }
            ListaArreglo();

        }

        static void ListaArreglo()
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Blue;


        }
    }
}
