using System;

class Program
{
    static void Main(string[] args)
    {
        // ================================
        // SECCIÓN 1 — FOR Y FOREACH
        // ================================

        int[] calificaciones = { 72, 85, 91, 60, 43, 78, 95, 55, 88, 67 };

        Console.WriteLine("=== REGISTRO DE CALIFICACIONES ===");

        //Recorrido ascendente
        for (int i = 0; i < calificaciones.Length; i++)
        {
            Console.WriteLine("Estudiante " + (i + 1) + ": " + calificaciones[i]);
        }

        Console.WriteLine("\n=== ORDEN DESCENDENTE ===");

        //Recorrido descendente
        for (int i = calificaciones.Length - 1; i >= 0; i--)
        {
            Console.WriteLine("Estudiante " + (i + 1) + ": " + calificaciones[i]);
        }

        Console.WriteLine("\n=== PROMEDIO DEL GRUPO ===");

        //Suma y promedio con foreach
        int suma = 0;

        foreach (int nota in calificaciones)
        {
            suma += nota;
        }

        double promedio = (double)suma / calificaciones.Length;

        Console.WriteLine("Suma total: " + suma);
        Console.WriteLine("Promedio: " + promedio);

        Console.WriteLine("\n=== POSICIONES PARES ===");

        //Índices pares
        for (int i = 0; i < calificaciones.Length; i += 2)
        {
            Console.WriteLine("Posición par: " + calificaciones[i]);
        }

        // ================================
        // SECCIÓN 2 — WHILE Y DO-WHILE
        // ================================

        Console.WriteLine("\n=== CONTROL DE ACCESO ===");

        int intentos = 0;
        string claveCorrecta = "sena2026";
        string claveIngresada = "";

        while (claveIngresada != claveCorrecta && intentos < 3)
        {
            Console.Write("Ingresa la clave: ");
            claveIngresada = Console.ReadLine();
            intentos++;

            if (claveIngresada != claveCorrecta)
            {
                Console.WriteLine("Clave incorrecta. Intentos restantes: " + (3 - intentos));
            }
        }

        if (claveIngresada == claveCorrecta)
        {
            Console.WriteLine("Acceso concedido.");
        }
        else
        {
            Console.WriteLine("Acceso bloqueado.");
        }

        Console.WriteLine("\n=== MENÚ PRINCIPAL ===");

        int opcion;

        do
        {
            Console.WriteLine("\n1. Ver promedio del grupo");
            Console.WriteLine("2. Ver calificación más alta");
            Console.WriteLine("3. Salir");
            Console.Write("Elige una opción: ");

            opcion = Convert.ToInt32(Console.ReadLine());

            if (opcion == 1)
            {
                Console.WriteLine("Promedio del grupo: " + promedio);
            }
            else if (opcion == 2)
            {
                int max = calificaciones[0];
                foreach (int nota in calificaciones)
                {
                    if (nota > max)
                        max = nota;
                }
                Console.WriteLine("Calificación más alta: " + max);
            }
            else if (opcion == 3)
            {
                Console.WriteLine("Hasta luego.");
            }
            else
            {
                Console.WriteLine("Opción no válida. Intenta de nuevo.");
            }

        } while (opcion != 3);

        // ================================
        // SECCIÓN 3 — BREAK Y CONTINUE
        // ================================

        Console.WriteLine("\n=== PRIMERA CALIFICACIÓN REPROBATORIA ===");

        for (int i = 0; i < calificaciones.Length; i++)
        {
            if (calificaciones[i] < 60)
            {
                Console.WriteLine("Encontrada en posición " + (i + 1) + ": " + calificaciones[i]);
                break;
            }
        }

        Console.WriteLine("\n=== ESTUDIANTES APROBADOS ===");

        int contadorAprobados = 0;

        foreach (int nota in calificaciones)
        {
            if (nota < 60)
                continue;

            Console.WriteLine("Aprobado: " + nota);
            contadorAprobados++;
        }

        Console.WriteLine("Total aprobados: " + contadorAprobados);

        Console.WriteLine("\n=== FILTRO COMBINADO ===");

        for (int i = 0; i < calificaciones.Length; i++)
        {
            if (calificaciones[i] < 70)
                continue;

            if (calificaciones[i] >= 95)
            {
                Console.WriteLine("Búsqueda detenida al encontrar: " + calificaciones[i]);
                break;
            }

            Console.WriteLine("Calificación procesada: " + calificaciones[i]);
        }
    }
}