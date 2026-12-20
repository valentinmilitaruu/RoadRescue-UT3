using System;
using System.Collections.Generic;

class Program
{
    // Fase 1: Estructuras de datos y bucle principal

    static void Main()
    {
        string[] nombresServicios = { "Remolque urbano", "Rescate interurbano", "Reparación in situ" };
        double[] preciosServicios = { 50.0, 80.0, 40.0 };

        string[] nombresModalidades = { "Diurno", "Nocturno / Festivo" };
        double[] recargosModalidades = { 0.0, 0.20 };

        Dictionary<string, double> catalogoExtras = new Dictionary<string, double>();
        catalogoExtras.Add("Vehículo de sustitución", 30.0);
        catalogoExtras.Add("Custodia en depósito", 20.0);
        catalogoExtras.Add("Grúa pluma de extracción", 50.0);

        Dictionary<int, string> tickets = new Dictionary<int, string>();

        List<int> historialNumeros = new List<int>();
        List<string> historialClientes = new List<string>();
        List<double> historialTotales = new List<double>();

        int[,] actividad = new int[3, 2];

        bool salir = false;
        while (salir == false)
        {
            MostrarMenuPrincipal();
            int opcion = LeerOpcion("Elige una opción (0-4): ", 0, 4);

            if (opcion == 1)
            {
                RegistrarAsistencia(nombresServicios, preciosServicios, nombresModalidades, recargosModalidades,
                    catalogoExtras, tickets, historialNumeros, historialClientes, historialTotales, actividad);
            }
            else if (opcion == 2)
            {
                MostrarResumenSesion(historialClientes, historialTotales);
            }
            else if (opcion == 3)
            {
                MostrarHistorial(historialNumeros, historialClientes, historialTotales, tickets);
            }
            else if (opcion == 4)
            {
                MostrarInformeActividad(actividad, nombresServicios, nombresModalidades);
            }
            else
            {
                MostrarDespedida(historialTotales);
                salir = true;
            }
        }
    }

    // Fase 2: Menú y lectura de datos

    static void MostrarMenuPrincipal()
    {
        Console.WriteLine("");
        Console.WriteLine("===================================");
        Console.WriteLine("   ROAD RESCUE - MENÚ PRINCIPAL");
        Console.WriteLine("===================================");
        Console.WriteLine("1. Nueva asistencia");
        Console.WriteLine("2. Resumen de la sesión");
        Console.WriteLine("3. Historial");
        Console.WriteLine("4. Informe de actividad");
        Console.WriteLine("0. Salir");
    }

    static int LeerOpcion(string mensaje, int min, int max)
    {
        int opcion = 0;
        bool valida = false;

        while (valida == false)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine()!;

            if (int.TryParse(entrada, out opcion) && opcion >= min && opcion <= max)
            {
                valida = true;
            }
            else
            {
                Console.WriteLine($"Opción no válida. Introduce un número entre {min} y {max}.");
            }
        }

        return opcion;
    }

    static string LeerTextoObligatorio(string mensaje)
    {
        string texto = "";

        while (texto == "")
        {
            Console.Write(mensaje);
            texto = Console.ReadLine()!.Trim();

            if (texto == "")
            {
                Console.WriteLine("Error: este dato no puede estar vacío.");
            }
        }

        return texto;
    }
}
