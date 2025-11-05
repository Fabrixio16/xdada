using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programa
{
    internal class ClaseMenu
    {
        //Creamos nuestro metodo para insertar un valor al final del arreglo
        public static void InsertarValor(int valor)
        {
            //Creamos una variable para obtener el tamaño del arreglo 
            int arregloTamano = Program.valorNumero.Length;

            //Cambiamos el tamaño del arreglo aumentando un valor al final
            Array.Resize(ref Program.valorNumero, arregloTamano + 1);

            //Insertar el numero a la última posición
            Program.valorNumero[Program.valorNumero.Length - 1] = valor;

        }
    }
}
