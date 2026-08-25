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

            decimal montoDescuento = subtotal * porcentajeAplicado;
            decimal totalParcial = subtotal - montoDescuento;

            int medioPago;
            bool pagoValido = false;
            decimal ajusteMedioPago = 0m;

            do
            {
                Console.WriteLine("\nSeleccione el medio de pago:");
                Console.WriteLine("1 - Efectivo");
                Console.WriteLine("2 - Débito");
                Console.WriteLine("3 - Crédito");
                Console.Write("Ingrese una opción (1-3): ");

                medioPago = Convert.ToInt32(Console.ReadLine());

                switch (medioPago)
                {
                    case 1:
                        ajusteMedioPago = totalParcial * -0.10m; 
                        pagoValido = true;
                        break;
                    case 2:
                        ajusteMedioPago = 0m; 
                        pagoValido = true;
                        break;
                    case 3:
                        ajusteMedioPago = totalParcial * 0.15m; 
                        pagoValido = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Por favor, ingrese 1, 2 o 3.");
                        break;
                }
            } while (!pagoValido);

            string lineaGuiones = "";
            for (int i = 0; i < 30; i++)
            {
                lineaGuiones += "-";
            }

            decimal totalDescuento = montoDescuento;
            decimal totalRecargo = 0m;

            if (ajusteMedioPago < 0)
            {
                totalDescuento += Math.Abs(ajusteMedioPago);
            }
            else if (ajusteMedioPago > 0)
            {
                totalRecargo += ajusteMedioPago;
            }

            decimal totalFinal = totalParcial + ajusteMedioPago;

            Console.WriteLine();
            Console.WriteLine($"{lineaGuiones}");
            Console.WriteLine($"       {NombreComercio}");
            Console.WriteLine($"{lineaGuiones}");
            Console.WriteLine($"Cajero: {nombreCajero}");
            Console.WriteLine($"Productos: {cantidadProductos}");
            Console.WriteLine($"Subtotal: {subtotal}");
            Console.WriteLine($"Descuento: {totalDescuento}");
            Console.WriteLine($"Recargo: {totalRecargo}");
            Console.WriteLine($"{lineaGuiones}");
            Console.WriteLine($"TOTAL: {totalFinal}");
            Console.WriteLine($"{lineaGuiones}");

            Console.ReadKey();
        }
    }
}