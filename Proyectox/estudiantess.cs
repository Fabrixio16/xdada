using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyectox
{
    internal class estudiantess
    {
        byte[] edades = new byte[0];
        int pos = 0;

        public void registrar()
        {
            byte ed;
            while (true)
            {
                Console.Write("\n Ingrese una edad: ");
                if (byte.TryParse(Console.ReadLine(), out ed) && ed >= 14 && ed <= 120)
                    break;
                else Console.WriteLine("Ingrese una edad valida!\n");
            }

            Array.Resize(ref edades, edades.Length + 1);
            edades[pos] = ed;
            pos++;
            Console.WriteLine("\nEdad registrado con exito. ");
        }

        public void mostrar()
        {
            Console.WriteLine();
            Console.Write("POS\tEDAD\n");
            for (int i = 0; i < edades.Length; i++)
            {
                Console.WriteLine(i + "\t" + edades[i]);
            }
        }
        public void eliminar()
        {
            Console.Write("\nIngrese la edad a eliminar: ");
            byte eli = byte.Parse(Console.ReadLine());

            int Indice = -1;
            for (int i = 0; i < edades.Length; i++)
            {
                if (edades[i] == eli)
                    Indice = i;
            }
            if (Indice != -1)
            {
                for (int j = Indice; j < edades.Length - 1; j++)
                    edades[j] = edades[j + 1];
                Array.Resize(ref edades, edades.Length - 1);
                pos--;
                Console.WriteLine("\nEliminado correctamente");

            }
            else Console.WriteLine("\nNo se puede eliminar porque no existe. ");
            }
        public void ordenar()
        {
            for (int i = 0; i < edades.Length - 1; i++)
            {
                for (int j = 0; j < edades.Length - 1 - i; j++)
                {
                    if (edades[j] < edades[j + 1])
                    {
                        byte temp = edades[j];
                        edades[j] = edades[j + 1];
                        edades[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("\nSe ordeno correctamente descendentemente");
        }
    }
}
