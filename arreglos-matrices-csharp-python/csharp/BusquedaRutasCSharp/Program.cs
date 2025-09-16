using System;

namespace BusquedaRutasCSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arreglos arreglos = new Arreglos();
            arreglos.Ejecutar();

            Matrices matrices = new Matrices();
            matrices.Ejecutar();

            BusquedaRutas busqueda = new BusquedaRutas();
            busqueda.Ejecutar();

            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}