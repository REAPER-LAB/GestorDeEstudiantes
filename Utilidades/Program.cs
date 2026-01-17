using System;
using System;

// Clase con métodos estáticos de utilidad
// static significa que no necesitamos crear un objeto para usarla
public static class Utilidades
{
    // Método público estático que lee una nota
    // Retorna un double (número decimal)
    public static double LeerNota(string mensaje)
    {
        double nota = 0;
        bool esValido = false;

        do
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();

            // Usamos el método privado EsNumero para validar
            if (EsNumero(entrada))
            {
                nota = Convert.ToDouble(entrada);
                esValido = true;
            }
            else
            {
                Console.WriteLine("Error: Debe ingresar un numero valido.");
            }
        } while (!esValido);

        return nota;
    }

    // Método público estático que lee texto
    // No permite que el usuario deje el campo vacío
    public static string LeerTexto(string mensaje)
    {
        string texto = "";
        bool esValido = false;

        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine();

            // Verificamos que no esté vacío
            if (!string.IsNullOrWhiteSpace(texto))
            {
                esValido = true;
            }
            else
            {
                Console.WriteLine("Error: No puede dejar este campo vacio.");
            }
        } while (!esValido);

        return texto;
    }

    // Método público estático que lee un número entero
    public static int LeerEntero(string mensaje)
    {
        int numero = 0;
        bool esValido = false;

        do
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();

            // TryParse intenta convertir y retorna true si lo logra
            if (int.TryParse(entrada, out numero))
            {
                esValido = true;
            }
            else
            {
                Console.WriteLine("Error: Debe ingresar un numero entero valido.");
            }
        } while (!esValido);

        return numero;
    }

    // SOBRECARGA DE MÉTODOS - Ejemplo 1
    // Este método muestra un mensaje una vez
    public static void MostrarMensaje(string texto)
    {
        Console.WriteLine(texto);
    }

    // SOBRECARGA DE MÉTODOS - Ejemplo 2
    // Este método tiene el mismo nombre pero recibe parámetros diferentes
    // Muestra un mensaje varias veces
    public static void MostrarMensaje(string texto, int veces)
    {
        for (int i = 0; i < veces; i++)
        {
            Console.WriteLine(texto);
        }
    }

    // Método que pausa el programa hasta que presiones una tecla
    public static void PausarConsola()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    // Método privado - solo se puede usar dentro de esta clase
    // Valida si un texto es un número
    private static bool EsNumero(string texto)
    {
        // Si está vacío, retornamos false
        if (string.IsNullOrWhiteSpace(texto))
        {
            return false;
        }

        // Intentamos convertir a double
        double resultado;
        bool sePuede = double.TryParse(texto, out resultado);
        return sePuede;
    }

    // Método que limpia la pantalla
    public static void LimpiarPantalla()
    {
        Console.Clear();
    }
}
using System;
using System;

// Clase con métodos estáticos de utilidad
// static significa que no necesitamos crear un objeto para usarla
public static class Utilidades
{
    // Método público estático que lee una nota
    // Retorna un double (número decimal)
    public static double LeerNota(string mensaje)
    {
        double nota = 0;
        bool esValido = false;

        do
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();

            // Usamos el método privado EsNumero para validar
            if (EsNumero(entrada))
            {
                nota = Convert.ToDouble(entrada);
                esValido = true;
            }
            else
            {
                Console.WriteLine("Error: Debe ingresar un numero valido.");
            }
        } while (!esValido);

        return nota;
    }

    // Método público estático que lee texto
    // No permite que el usuario deje el campo vacío
    public static string LeerTexto(string mensaje)
    {
        string texto = "";
        bool esValido = false;

        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine();

            // Verificamos que no esté vacío
            if (!string.IsNullOrWhiteSpace(texto))
            {
                esValido = true;
            }
            else
            {
                Console.WriteLine("Error: No puede dejar este campo vacio.");
            }
        } while (!esValido);

        return texto;
    }

    // Método público estático que lee un número entero
    public static int LeerEntero(string mensaje)
    {
        int numero = 0;
        bool esValido = false;

        do
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();

            // TryParse intenta convertir y retorna true si lo logra
            if (int.TryParse(entrada, out numero))
            {
                esValido = true;
            }
            else
            {
                Console.WriteLine("Error: Debe ingresar un numero entero valido.");
            }
        } while (!esValido);

        return numero;
    }

    // SOBRECARGA DE MÉTODOS - Ejemplo 1
    // Este método muestra un mensaje una vez
    public static void MostrarMensaje(string texto)
    {
        Console.WriteLine(texto);
    }

    // SOBRECARGA DE MÉTODOS - Ejemplo 2
    // Este método tiene el mismo nombre pero recibe parámetros diferentes
    // Muestra un mensaje varias veces
    public static void MostrarMensaje(string texto, int veces)
    {
        for (int i = 0; i < veces; i++)
        {
            Console.WriteLine(texto);
        }
    }

    // Método que pausa el programa hasta que presiones una tecla
    public static void PausarConsola()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    // Método privado - solo se puede usar dentro de esta clase
    // Valida si un texto es un número
    private static bool EsNumero(string texto)
    {
        // Si está vacío, retornamos false
        if (string.IsNullOrWhiteSpace(texto))
        {
            return false;
        }

        // Intentamos convertir a double
        double resultado;
        bool sePuede = double.TryParse(texto, out resultado);
        return sePuede;
    }

    // Método que limpia la pantalla
    public static void LimpiarPantalla()
    {
        Console.Clear();
    }
}
}