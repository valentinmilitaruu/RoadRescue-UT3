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

    // Fase 3: Registro de una nueva asistencia

    static void RegistrarAsistencia(string[] nombresServicios, double[] preciosServicios,
        string[] nombresModalidades, double[] recargosModalidades, Dictionary<string, double> catalogoExtras,
        Dictionary<int, string> tickets, List<int> historialNumeros, List<string> historialClientes,
        List<double> historialTotales, int[,] actividad)
    {
        string cliente = LeerTextoObligatorio("Introduce el nombre del cliente: ");
        int servicio = SeleccionarServicio(nombresServicios, preciosServicios);
        List<string> extras = GestionarExtras(catalogoExtras, preciosServicios[servicio]);
        int modalidad = SeleccionarModalidad(nombresModalidades, recargosModalidades);

        double recargo;
        double subtotal;
        double descuento;
        double totalFinal = CalcularTotal(preciosServicios[servicio], recargosModalidades[modalidad],
            extras, catalogoExtras, out recargo, out subtotal, out descuento);

        int confirmar = LeerOpcion("¿Confirmar la operación? (1 = Sí, 0 = No): ", 0, 1);
        if (confirmar == 0)
        {
            Console.WriteLine("Operación cancelada. No se ha guardado nada.");
            return;
        }

        double entregado = CobrarOperacion(totalFinal);

        int numero = historialNumeros.Count + 1;
        string ticket = GenerarJustificante(numero, cliente, nombresServicios[servicio], preciosServicios[servicio],
            nombresModalidades[modalidad], recargo, extras, catalogoExtras, subtotal, descuento, totalFinal, entregado);
        Console.WriteLine(ticket);

        historialNumeros.Add(numero);
        historialClientes.Add(cliente);
        historialTotales.Add(totalFinal);
        tickets.Add(numero, ticket);
        actividad[servicio, modalidad]++;
    }

    // Fase 4: Selección de servicio y horario

    static int SeleccionarServicio(string[] nombres, double[] precios)
    {
        Console.WriteLine("");
        Console.WriteLine("--- SERVICIOS PRINCIPALES ---");
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {nombres[i]} ({precios[i].ToString("F2")} €)");
        }

        return LeerOpcion($"Selecciona el servicio (1-{nombres.Length}): ", 1, nombres.Length) - 1;
    }

    static int SeleccionarModalidad(string[] nombres, double[] recargos)
    {
        Console.WriteLine("");
        Console.WriteLine("--- HORARIO DE ATENCIÓN ---");
        for (int i = 0; i < nombres.Length; i++)
        {
            if (recargos[i] == 0)
            {
                Console.WriteLine($"{i + 1}. {nombres[i]} (Sin recargo)");
            }
            else
            {
                Console.WriteLine($"{i + 1}. {nombres[i]} (+{recargos[i] * 100}% sobre el servicio principal)");
            }
        }

        return LeerOpcion($"Selecciona el horario (1-{nombres.Length}): ", 1, nombres.Length) - 1;
    }
}
