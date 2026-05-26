using System;

namespace Proyecto
{
    internal static class Program
    {
        private static void Main()
        {
            var arbolEmpleados = new ArbolBBP();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Menú:");
                Console.WriteLine("1) Agregar");
                Console.WriteLine("2) Listar1 (InOrden por Código)");
                Console.WriteLine("3) Listar2 (PosOrden por Antiguedad)");
                Console.WriteLine("4) Mayores de cierta Antiguedad");
                Console.WriteLine("5) Penultimo");
                Console.WriteLine("9) Fin");
                Console.Write("Opción: ");
                var opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1":
                        AgregarEmpleado(arbolEmpleados);
                        break;
                    case "2":
                        Console.WriteLine("Listado InOrden (por código):");
                        arbolEmpleados.MuestraInCodigo();
                        Pausa();
                        break;
                    case "3":
                        Console.WriteLine("Listado PosOrden (por antiguedad):");
                        arbolEmpleados.MuestraPosAntiguedad();
                        Pausa();
                        break;
                    case "4":
                        int antig = LeerEntero("Ingrese antiguedad a comparar: ");
                        int cantidad = arbolEmpleados.MayoresA(antig);
                        Console.WriteLine($"Cantidad de empleados con antiguedad mayor a {antig}: {cantidad}");
                        Pausa();
                        break;
                    case "5":
                        string pen = arbolEmpleados.Penultimo();
                        Console.WriteLine("Penúltimo según código:");
                        Console.WriteLine(pen);
                        Pausa();
                        break;
                    case "9":
                        Console.WriteLine("Fin.");
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        Pausa();
                        break;
                }
            }
        }

        private static void AgregarEmpleado(ArbolBBP arbol)
        {
            int codigo = LeerEntero("Ingrese código (entero): ");
            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;
            int antiguedad = LeerEntero("Ingrese antiguedad (años, entero): ");

            var emp = new Empleado(codigo, nombre, antiguedad);
            arbol.Agrega(emp);
            Console.WriteLine("Empleado agregado.");
            Pausa();
        }

        private static int LeerEntero(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                var input = Console.ReadLine();
                if (int.TryParse(input, out int valor))
                {
                    return valor;
                }
                Console.WriteLine("Entrada inválida. Debe ingresar un número entero.");
            }
        }

        private static void Pausa()
        {
            Console.WriteLine();
            Console.WriteLine("Presione Enter para continuar...");
            Console.ReadLine();
        }
    }
}