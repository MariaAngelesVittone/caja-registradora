using System;

namespace KioscoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Constante con el nombre del comercio
            const string NombreComercio = "KIOSCO EL RECREO";

            // 2. Pedir el nombre de quien atiende la caja
            Console.WriteLine($"=== {NombreComercio} ===");
            Console.Write("Nombre del cajero: ");
            string nombreCajero = Console.ReadLine();

            // 3. Mostrar el saludo combinando ambos datos con interpolación ($)
            Console.WriteLine($"Bienvenida, {nombreCajero}. Caja abierta.");

            Console.Write("Nombre del producto: ");
            string nombreProducto = Console.ReadLine();

            Console.Write("Precio del producto: ");
            decimal precioProducto = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine($"Producto cargado: {nombreProducto} - {precioProducto}");

            // Pausa para que la consola no se cierre de golpe
            Console.ReadKey();
        }
    }
}