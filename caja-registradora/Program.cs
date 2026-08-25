using System;

namespace KioscoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            const decimal UmbralDescuentoAlto = 50000m;
            const decimal PorcentajeDescuentoAlto = 0.10m;

            const decimal UmbralDescuentoMedio = 20000m;
            const decimal PorcentajeDescuentoMedio = 0.05m; 
            const string NombreComercio = "KIOSCO EL RECREO";

            Console.WriteLine($"=== {NombreComercio} ===");
            Console.Write("Nombre del cajero: ");
            string nombreCajero = Console.ReadLine();

            Console.WriteLine($"Bienvenida, {nombreCajero}. Caja abierta.\n");

            decimal subtotal = 0;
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

                        subtotal += precioProducto;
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

            decimal porcentajeAplicado = 0m;

            if (subtotal > UmbralDescuentoAlto)
            {
                porcentajeAplicado = PorcentajeDescuentoAlto;
            }
            else if (subtotal > UmbralDescuentoMedio)
            {
                porcentajeAplicado = PorcentajeDescuentoMedio;
            }
            else
            {
                porcentajeAplicado = 0m; 
            }

            decimal montoDescuento = subtotal * porcentajeAplicado;
            decimal totalFinal = subtotal - montoDescuento;

            Console.WriteLine("\n=== RESUMEN DE VENTA ===");
            Console.WriteLine($"Cantidad de productos: {cantidadProductos}");
            Console.WriteLine($"Subtotal: ${subtotal}");
            Console.WriteLine($"Descuento aplicado ({porcentajeAplicado * 100}%): -${montoDescuento}");
            Console.WriteLine($"Total final ha pagar: ${totalFinal}");

            Console.ReadKey();
        }
    }
}