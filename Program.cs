using Herencia_Agregacion_Composicion.Clases;
using Herencia_Agregacion_Composicion.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia_Agregacion_Composicion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            cargarMenu();
        }

        private static void cargarMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Menú de Opciones:");
                Console.WriteLine("1. Registrar Cliente");
                Console.WriteLine("2. Listar Clientes");
                Console.WriteLine("3. Registrar Factura");
                Console.WriteLine("4. Listar Factura");
                Console.WriteLine("5. Registrar Artículo");
                Console.WriteLine("6. Listar Artículo");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        registrarCliente();
                        break;
                    case "2":
                        listarClientes();
                        break;
                    case "3":
                        RegistrarFactura();
                        break;
                    case "4":
                        ListarFacturas();
                        break;
                    case "5":
                        RegistarArticulo();
                        break;
                    case "6":
                        ListarArticulo();
                        break;
                    case "7":
                        Console.WriteLine("Saliendo del programa...");
                        Console.ReadLine();
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        Console.ReadLine();
                        break;
                }



            }
        }

        private static void ListarArticulo()
        {
            Console.Clear();
            Console.WriteLine("--- Lista de Artículos ---");
            foreach (var articulo in DataBase.BaseDatos.Articulos)
            {
                articulo.ImprimirArticulo();
                Console.WriteLine("------------------------");
            }
        }

        private static void RegistarArticulo()
        {
            Console.Clear();
            Console.WriteLine("--- Registro de Artículo ---");
            Console.Write("Código: ");
            string codigo = Console.ReadLine();
            Console.Write("Descripción: ");
            string descripcion = Console.ReadLine();
            Console.Write("Precio: ");
            decimal precio = decimal.Parse(Console.ReadLine());
            Clases.Articulo nuevoArticulo = new Clases.Articulo(codigo, descripcion, precio);
            Console.WriteLine("Artículo registrado exitosamente.");
            Console.ReadLine();
        }

        private static void ListarFacturas()
        {
            Console.Clear();
            Console.WriteLine("--- Lista de Facturas ---");
            foreach (var factura in DataBase.BaseDatos.Facturas)
            {
                factura.ImprimirFactura();                                
                Console.WriteLine("------------------------");
            }
            Console.ReadLine();
        }

        private static void RegistrarFactura()
        {
            Console.Clear();
            Console.WriteLine("--- Registrar Factura ---");
            Console.Write("Fecha (dd/mm/yyyy): ");
            DateTime fecha = DateTime.Parse(Console.ReadLine());
            Console.Write("Cédula Cliente: ");
            string cedula = Console.ReadLine();
            Clases.Cliente cliente = DataBase.BaseDatos.GetClienteByCedula(cedula);
            if (cliente == null)
            {
                Console.WriteLine("Cliente no encontrado.");
                Console.ReadLine();
                return;
            }
            Clases.Factura nuevafactura = new Clases.Factura(fecha, cliente);
            while (true)
            {
                Console.Write("Código Artículo (o '000' para terminar): ");
                string codigo = Console.ReadLine();
                if (codigo.ToLower() == "000") break;
                Clases.Articulo articulo = DataBase.BaseDatos.GetArticuloByCodigo(codigo);
                if (articulo == null)
                {
                    Console.WriteLine("Artículo no encontrado.");
                }
                else
                {
                    nuevafactura.addArticulo(articulo);
                    Console.WriteLine("Artículo agregado a la factura.");
                }
            }                        
            Console.WriteLine("Factura registrada exitosamente.");
            Console.ReadLine();
        }
    
        

        private static void listarClientes()
        {
            Console.Clear();
            Console.WriteLine("--- Listado de Clientes ---");
            foreach (var cliente in DataBase.BaseDatos.Clientes)
            {
                cliente.ImprimirCliente();
                Console.WriteLine("-----------------------------");
            }
            Console.ReadLine();
        }

        private static void registrarCliente()
        {
            Console.Clear();
            Console.WriteLine("--- Registro de Cliente ---");
            Console.Write("Cédula: ");
            string cedula = Console.ReadLine();
            Console.Write("Nombres: ");
            string nombres = Console.ReadLine();
            Console.Write("Apellidos: ");
            string apellidos = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine();
            Console.Write("Dirección: ");
            string direccion = Console.ReadLine();
            Console.Write("Ciudad: ");
            string ciudad = Console.ReadLine();
            Clases.Cliente nuevoCliente = new Clases.Cliente(cedula, nombres, apellidos, email, telefono, direccion, ciudad);
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Cliente registrado exitosamente.");
            Console.ReadLine();
        }
    }
}