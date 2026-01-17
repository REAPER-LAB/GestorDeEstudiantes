using System;

namespace GestorDeEstudiantes
{
    class Program
    {
        static void Main(string[] args)
        {
            Estudiante estudiante = new Estudiante();
            int opcion = 0;
            bool salir = false;

            do
            {
                try
                {
                    MostrarMenu();
                    opcion = Utilidades.LeerEntero("Seleccione una opcion: ");
                    Console.WriteLine();

                    switch (opcion)
                    {
                        case 1:
                            estudiante.RegistrarDatos();
                            Utilidades.PausarConsola();
                            break;

                        case 2:
                            if (estudiante.TieneDatos())
                            {
                                estudiante.MostrarResumen();
                            }
                            else
                            {
                                Console.WriteLine("No hay estudiante registrado.");
                                Console.WriteLine("Por favor, registre uno primero.");
                            }
                            Utilidades.PausarConsola();
                            break;

                        case 3:
                            if (estudiante.TieneDatos())
                            {
                                double promedio = estudiante.CalcularPromedio();
                                Console.WriteLine("\n=== PROMEDIO ===");
                                Console.WriteLine("El promedio es: " + promedio.ToString("F2"));

                                string mat = estudiante.ObtenerMatricula();
                                Console.WriteLine("Matricula: " + mat);
                                Console.WriteLine("================\n");
                            }
                            else
                            {
                                Console.WriteLine("No hay estudiante registrado.");
                                Console.WriteLine("Por favor, registre uno primero.");
                            }
                            Utilidades.PausarConsola();
                            break;

                        case 4:
                            Console.WriteLine("\n=================================");
                            Console.WriteLine("Gracias por usar el sistema");
                            Console.WriteLine("Hasta pronto!");
                            Console.WriteLine("=================================\n");
                            salir = true;
                            break;

                        default:
                            Console.WriteLine("Opcion invalida.");
                            Console.WriteLine("Por favor, seleccione una opcion del 1 al 4.");
                            Utilidades.PausarConsola();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nOcurrio un error: " + ex.Message);
                    Console.WriteLine("El programa continuara ejecutandose...\n");
                    Utilidades.PausarConsola();
                }

            } while (!salir);
        }

        static void MostrarMenu()
        {
            Utilidades.LimpiarPantalla();

            Console.WriteLine("=====================================");
            Console.WriteLine("   GESTOR DE ESTUDIANTES v1.0");
            Console.WriteLine("=====================================");
            Console.WriteLine();
            Console.WriteLine("--- MENU PRINCIPAL ---");
            Console.WriteLine("1. Registrar estudiante");
            Console.WriteLine("2. Mostrar resumen del estudiante");
            Console.WriteLine("3. Calcular promedio");
            Console.WriteLine("4. Salir");
            Console.WriteLine();
        }
    }
}