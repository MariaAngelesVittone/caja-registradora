using System;

namespace KioscoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            const string NombreComercio = "KIOSCO EL RECREO";

            Console.WriteLine($"=== {NombreComercio} ===");
            Console.Write("Nombre del cajero: ");
            string nombreCajero = Console.ReadLine();

            Console.WriteLine($"Bienvenida, {nombreCajero}. Caja abierta.\n");

            decimal totalVenta = 0;
            int cantidadProductos = 0;
            int opcion;

            do
            {
                Console.WriteLine("¿Qué desea hacer?");
                Console.WriteLine("1 - Cargar un producto");
                Console.WriteLine("2 - Cerrar la venta");
                Console.Write("Ingrese una opción: ");

                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del producto: ");
                        string nombreProducto = Console.ReadLine();

                        Console.Write("Precio del producto: ");
                        decimal precioProducto = Convert.ToDecimal(Console.ReadLine());

                        totalVenta += precioProducto;
                        cantidadProductos++;

                        Console.WriteLine($"Producto cargado: {nombreProducto} - ${precioProducto}\n");
                        break;

                    case 2:
                        Console.WriteLine("\nCerrando la venta...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Por favor, ingrese 1 o 2.\n");
                        break;
                }

            } while (opcion != 2);

            Console.WriteLine("\n=== RESUMEN DE VENTA ===");
            Console.WriteLine($"Cantidad de productos: {cantidadProductos}");
            Console.WriteLine($"Total a pagar: ${totalVenta}");

            
            Console.ReadKey();
        }
    }
}