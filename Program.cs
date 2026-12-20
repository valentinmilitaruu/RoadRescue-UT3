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
}
