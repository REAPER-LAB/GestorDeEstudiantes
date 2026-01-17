using System;

namespace GestorDeEstudiantes
{
    // Clase que representa a un estudiante
    public class Estudiante
    {
        // Atributos privados - nadie puede acceder directamente desde afuera
        private string nombre;
        private string matricula;
        private double nota1;
        private double nota2;
        private double nota3;

        // Constructor - se ejecuta cuando creamos un nuevo estudiante
        public Estudiante()
        {
            nombre = "";
            matricula = "";
            nota1 = 0;
            nota2 = 0;
            nota3 = 0;
        }

        // Método público - puede ser llamado desde cualquier parte
        // Este método pide los datos al usuario
        public void RegistrarDatos()
        {
            Console.WriteLine("\n=== REGISTRO DE ESTUDIANTE ===\n");

            // Pedimos nombre y matrícula usando métodos de Utilidades
            nombre = Utilidades.LeerTexto("Ingrese el nombre del estudiante: ");
            matricula = Utilidades.LeerTexto("Ingrese la matricula: ");

            // Pedimos las 3 notas y las validamos
            bool esValida = false;

            do
            {
                nota1 = Utilidades.LeerNota("Ingrese la primera nota (0-100): ");
                esValida = ValidarNota(nota1);
                if (!esValida)
                {
                    Console.WriteLine("Error: La nota debe estar entre 0 y 100");
                }
            } while (!esValida);

            do
            {
                nota2 = Utilidades.LeerNota("Ingrese la segunda nota (0-100): ");
                esValida = ValidarNota(nota2);
                if (!esValida)
                {
                    Console.WriteLine("Error: La nota debe estar entre 0 y 100");
                }
            } while (!esValida);

            do
            {
                nota3 = Utilidades.LeerNota("Ingrese la tercera nota (0-100): ");
                esValida = ValidarNota(nota3);
                if (!esValida)
                {
                    Console.WriteLine("Error: La nota debe estar entre 0 y 100");
                }
            } while (!esValida);

            Console.WriteLine("\nEstudiante registrado exitosamente.\n");
        }

        // Método público que calcula y retorna el promedio
        public double CalcularPromedio()
        {
            double promedio = (nota1 + nota2 + nota3) / 3.0;
            return promedio;
        }

        // Método público que muestra toda la información del estudiante
        public void MostrarResumen()
        {
            double promedio = CalcularPromedio();
            string estatus = DeterminarEstatus(promedio);

            Console.WriteLine("\n=== RESUMEN DEL ESTUDIANTE ===");
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Matricula: " + matricula);
            Console.WriteLine("Nota 1: " + nota1);
            Console.WriteLine("Nota 2: " + nota2);
            Console.WriteLine("Nota 3: " + nota3);
            Console.WriteLine("Promedio: " + promedio.ToString("F2"));
            Console.WriteLine("Estatus: " + estatus);
            Console.WriteLine("==============================\n");
        }

        // Método privado - solo puede usarse dentro de esta clase
        // Valida que la nota esté entre 0 y 100
        private bool ValidarNota(double nota)
        {
            if (nota >= 0 && nota <= 100)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Método privado - determina si aprobó o reprobó
        private string DeterminarEstatus(double promedio)
        {
            if (promedio >= 70)
            {
                return "Aprobado";
            }
            else
            {
                return "Reprobado";
            }
        }

        // Método internal - accesible solo en el mismo proyecto
        // Sirve para demostrar este modificador de acceso
        internal string ObtenerMatricula()
        {
            return matricula;
        }

        // Método público que verifica si ya se registraron datos
        public bool TieneDatos()
        {
            if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(matricula))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}