namespace Examen_1_Ejercicio_1
{
    using System;

    namespace ElectroPlusInventario
    {
        internal class Program
        {
            // Clase Producto
            public class Producto
            {
                public string Codigo { get; set; }
                public string Nombre { get; set; }
                public decimal Precio { get; set; }
                public int Cantidad { get; set; }
            }

            static void Main(string[] args)
            {
                List<Producto> inventario = new List<Producto>();
                bool continuar = true;

                while (continuar)
                {
                    Console.Clear();
                    Console.WriteLine("Inventario Rápido - Tienda ElectroPlus");
                    Console.WriteLine("1. Agregar producto");
                    Console.WriteLine("2. Listar productos");
                    Console.WriteLine("3. Buscar producto por código");
                    Console.WriteLine("4. Mostrar productos con cantidad = 0");
                    Console.WriteLine("5. Salir");
                    Console.Write("Seleccione una opción: ");

                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            AgregarProducto(inventario);
                            break;

                        case "2":
                            ListarProductos(inventario);
                            break;

                        case "3":
                            BuscarPorCodigo(inventario);
                            break;

                        case "4":
                            MostrarSinStock(inventario);
                            break;

                        case "5":
                            continuar = false;
                            break;

                        default:
                            Console.WriteLine("Se ha ingresado un dato incorrecto, intente nuevamente.");
                            Console.ReadKey();
                            break;
                    }
                }
            }

            static void AgregarProducto(List<Producto> inventario)
            {
                Console.Clear();
                Console.WriteLine("Agregar Producto");

                Console.Write("Código: ");
                string codigo = Console.ReadLine();

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                decimal precio = 0;
                bool precioValido = false;
                while (!precioValido)
                {
                    Console.Write("Precio: ");
                    try
                    {
                        precio = Convert.ToDecimal(Console.ReadLine());
                        precioValido = true;
                    }
                    catch
                    {
                        Console.WriteLine("Debe digitar un valor valido para el precio");
                    }
                }

                int cantidad = 0;
                bool cantidadValida = false;
                while (!cantidadValida)
                {
                    Console.Write("Cantidad: ");
                    try
                    {
                        cantidad = Convert.ToInt32(Console.ReadLine());
                        cantidadValida = true;
                    }
                    catch
                    {
                        Console.WriteLine("Digite un número correcto para la cantidad.");
                    }
                }

                inventario.Add(new Producto
                {
                    Codigo = codigo,
                    Nombre = nombre,
                    Precio = precio,
                    Cantidad = cantidad
                });

                Console.WriteLine("\nProducto agregado correctamente.");
                Console.WriteLine("Presione una tecla para continuar");
                Console.ReadKey();
            }

            static void ListarProductos(List<Producto> inventario)
            {
                Console.Clear();
                Console.WriteLine("Lista de Productos");
                Console.WriteLine("Código\tNombre\tPrecio\tCantidad");

                foreach (var p in inventario)
                {
                    Console.WriteLine($"{p.Codigo}\t{p.Nombre}\t{p.Precio}\t{p.Cantidad}");
                }

                Console.WriteLine("\nPresione una tecla para continuar");
                Console.ReadKey();
            }

            static void BuscarPorCodigo(List<Producto> inventario)
            {
                Console.Clear();
                Console.Write("Ingrese el código a buscar: ");
                string codigo = Console.ReadLine();

                var producto = inventario.Find(p => p.Codigo == codigo);

                if (producto != null)
                {
                    Console.WriteLine($"Encontrado: {producto.Nombre} | Precio: {producto.Precio} | Cantidad: {producto.Cantidad}");
                }
                else
                {
                    Console.WriteLine("Producto no encontrado.");
                }

                Console.WriteLine("Presione una tecla para continuar");
                Console.ReadKey();
            }

            static void MostrarSinStock(List<Producto> inventario)
            {
                Console.Clear();
                Console.WriteLine("Producto no cuenta con cantidad disponible");
                Console.WriteLine("Código\tNombre\tPrecio\tCantidad");

                foreach (var p in inventario)
                {
                    if (p.Cantidad == 0)
                    {
                        Console.WriteLine($"{p.Codigo}\t{p.Nombre}\t{p.Precio}\t{p.Cantidad}");
                    }
                }

                Console.WriteLine("\nPresione una tecla para continuar");
                Console.ReadKey();
            }
        }
    }

}
