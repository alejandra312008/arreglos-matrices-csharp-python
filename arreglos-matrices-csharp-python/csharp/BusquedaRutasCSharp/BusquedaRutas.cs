using System;

namespace BusquedaRutasCSharp
{
    internal class BusquedaRutas
    {
        public void Ejecutar()
        {
            // Matriz 3x3
            int[,] matriz = { 
                { 1, 2, 3 }, 
                { 4, 9, 6 }, 
                { 7, 8, 5 } 
            };

            bool encontrado = false;
            int buscado = 9;

            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    if (matriz[i, j] == buscado)
                    {
                        Console.WriteLine($"\nEl número {buscado} fue encontrado en la posición [{i},{j}]");
                        encontrado = true;
                    }
                }
            }

            if (!encontrado)
                Console.WriteLine($"\nEl número {buscado} no se encontró en la matriz.");
        }
    }
}
