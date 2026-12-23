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

    // Fase 5: Gestión de extras

    static List<string> GestionarExtras(Dictionary<string, double> catalogo, double precioServicio)
    {
        List<string> seleccionados = new List<string>();
        bool terminar = false;

        while (terminar == false)
        {
            Console.WriteLine("");
            Console.WriteLine("--- EXTRAS ---");
            Console.WriteLine("1. Añadir extra");
            Console.WriteLine("2. Quitar extra");
            Console.WriteLine("0. Terminar");
            int opcion = LeerOpcion("Elige una opción (0-2): ", 0, 2);

            if (opcion == 0)
            {
                terminar = true;
            }
            else if (opcion == 1)
            {
                AnadirExtra(catalogo, seleccionados, precioServicio);
            }
            else
            {
                QuitarExtra(catalogo, seleccionados, precioServicio);
            }
        }

        return seleccionados;
    }

    static void AnadirExtra(Dictionary<string, double> catalogo, List<string> seleccionados, double precioServicio)
    {
        List<string> nombres = new List<string>();

        Console.WriteLine("");
        foreach (KeyValuePair<string, double> extra in catalogo)
        {
            nombres.Add(extra.Key);
            Console.WriteLine($"{nombres.Count}. {extra.Key} (+{extra.Value.ToString("F2")} €)");
        }
        Console.WriteLine("0. Volver");

        int opcion = LeerOpcion($"Extra a añadir (0-{nombres.Count}): ", 0, nombres.Count);
        if (opcion > 0)
        {
            string elegido = nombres[opcion - 1];

            if (seleccionados.Contains(elegido))
            {
                Console.WriteLine("Aviso: ya has añadido este extra. No se cobrará doble.");
            }
            else
            {
                seleccionados.Add(elegido);
                Console.WriteLine($"Extra añadido: {elegido}");
                MostrarEstadoExtras(catalogo, seleccionados, precioServicio);
            }
        }
    }

    static void QuitarExtra(Dictionary<string, double> catalogo, List<string> seleccionados, double precioServicio)
    {
        if (seleccionados.Count == 0)
        {
            Console.WriteLine("Aviso: no hay extras para quitar.");
            return;
        }

        Console.WriteLine("");
        for (int i = 0; i < seleccionados.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {seleccionados[i]}");
        }
        Console.WriteLine("0. Volver");

        int opcion = LeerOpcion($"Extra a quitar (0-{seleccionados.Count}): ", 0, seleccionados.Count);
        if (opcion > 0)
        {
            Console.WriteLine($"Extra quitado: {seleccionados[opcion - 1]}");
            seleccionados.RemoveAt(opcion - 1);
            MostrarEstadoExtras(catalogo, seleccionados, precioServicio);
        }
    }

    static void MostrarEstadoExtras(Dictionary<string, double> catalogo, List<string> seleccionados, double precioServicio)
    {
        double provisional = precioServicio + SumarExtras(seleccionados, catalogo);
        Console.WriteLine($"Extras seleccionados: {seleccionados.Count}");
        Console.WriteLine($"Total provisional (servicio + extras): {provisional.ToString("F2")} €");
    }

    static double SumarExtras(List<string> extras, Dictionary<string, double> catalogo)
    {
        double suma = 0;
        foreach (string extra in extras)
        {
            suma += catalogo[extra];
        }
        return suma;
    }

    // Fase 6: Cálculo del total y cobro

    static double CalcularTotal(double precioServicio, double porcentajeRecargo, List<string> extras,
        Dictionary<string, double> catalogo, out double recargo, out double subtotal, out double descuento)
    {
        double precioExtras = SumarExtras(extras, catalogo);

        recargo = precioServicio * porcentajeRecargo;
        subtotal = precioServicio + precioExtras + recargo;

        descuento = 0;
        if (subtotal > 100)
        {
            descuento = subtotal * 0.10;
        }

        double totalFinal = Math.Round(subtotal - descuento, 2);

        Console.WriteLine("");
        Console.WriteLine("--- DESGLOSE ---");
        Console.WriteLine($"Servicio: {precioServicio.ToString("F2")} €");
        Console.WriteLine($"Extras ({extras.Count}): {precioExtras.ToString("F2")} €");
        Console.WriteLine($"Recargo horario: {recargo.ToString("F2")} €");
        Console.WriteLine($"Subtotal: {subtotal.ToString("F2")} €");
        Console.WriteLine($"Descuento: -{descuento.ToString("F2")} €");
        Console.WriteLine($"TOTAL A COBRAR: {totalFinal.ToString("F2")} €");

        return totalFinal;
    }

    static double CobrarOperacion(double totalFinal)
    {
        double entregado = 0;
        bool pagado = false;

        while (pagado == false)
        {
            Console.Write("Introduce el dinero entregado por el cliente: ");
            string entrada = Console.ReadLine()!;

            if (double.TryParse(entrada, out entregado) == false)
            {
                Console.WriteLine("Error: introduce una cantidad válida.");
            }
            else if (entregado < 0)
            {
                Console.WriteLine("Error: el importe no puede ser negativo.");
            }
            else if (entregado >= totalFinal)
            {
                pagado = true;
            }
            else
            {
                Console.WriteLine($"Pago insuficiente. Falta {(totalFinal - entregado).ToString("F2")} €. Introduce el importe completo.");
            }
        }

        return entregado;
    }

    // Fase 7: Justificante

    static string GenerarJustificante(int numero, string cliente, string servicio, double precioServicio,
        string modalidad, double recargo, List<string> extras, Dictionary<string, double> catalogo,
        double subtotal, double descuento, double totalFinal, double entregado)
    {
        double cambio = entregado - totalFinal;

        string ticket = "\n===================================\n";
        ticket += "       TICKET DE ROAD RESCUE\n";
        ticket += "===================================\n";
        ticket += $"Nº Operación: {numero}\n";
        ticket += $"Cliente: {cliente}\n";
        ticket += $"Servicio: {servicio} ({precioServicio.ToString("F2")} €)\n";
        ticket += $"Horario: {modalidad} (+{recargo.ToString("F2")} €)\n";

        if (extras.Count == 0)
        {
            ticket += "Extras: Ninguno\n";
        }
        else
        {
            ticket += $"Extras ({extras.Count}):\n";
            foreach (string extra in extras)
            {
                ticket += $" - {extra} ({catalogo[extra].ToString("F2")} €)\n";
            }
        }

        ticket += "-----------------------------------\n";
        ticket += $"Subtotal: {subtotal.ToString("F2")} €\n";
        if (descuento > 0)
        {
            ticket += $"Descuento (10% por importe > 100 €): -{descuento.ToString("F2")} €\n";
        }
        ticket += $"TOTAL: {totalFinal.ToString("F2")} €\n";
        ticket += $"Entregado: {entregado.ToString("F2")} €\n";
        ticket += $"Cambio: {cambio.ToString("F2")} €\n";
        ticket += "===================================";

        return ticket;
    }

    // Fase 8: Resumen, historial, informe y salida

    static double SumarTotales(List<double> totales)
    {
        double suma = 0;
        foreach (double total in totales)
        {
            suma += total;
        }
        return suma;
    }

    static void MostrarResumenSesion(List<string> clientes, List<double> totales)
    {
        Console.WriteLine("");
        Console.WriteLine("--- RESUMEN DE LA SESIÓN ---");

        if (totales.Count == 0)
        {
            Console.WriteLine("Aún no hay asistencias registradas en esta sesión.");
            return;
        }

        double suma = SumarTotales(totales);
        double media = suma / totales.Count;

        int posicionMayor = 0;
        for (int i = 1; i < totales.Count; i++)
        {
            if (totales[i] > totales[posicionMayor])
            {
                posicionMayor = i;
            }
        }

        Console.WriteLine($"Asistencias cobradas: {totales.Count}");
        Console.WriteLine($"Recaudación total: {suma.ToString("F2")} €");
        Console.WriteLine($"Importe medio: {media.ToString("F2")} €");
        Console.WriteLine($"Servicio más caro: {totales[posicionMayor].ToString("F2")} € (Cliente: {clientes[posicionMayor]})");
    }

    static void MostrarHistorial(List<int> numeros, List<string> clientes, List<double> totales,
        Dictionary<int, string> tickets)
    {
        Console.WriteLine("");
        Console.WriteLine("--- HISTORIAL ---");

        if (numeros.Count == 0)
        {
            Console.WriteLine("Aún no hay asistencias registradas en esta sesión.");
            return;
        }

        for (int i = 0; i < numeros.Count; i++)
        {
            Console.WriteLine($"Nº {numeros[i]} | {clientes[i]} | {totales[i].ToString("F2")} €");
        }

        int numero = LeerOpcion("Número de operación para ver su ticket (0 = volver): ", 0, int.MaxValue);
        if (numero > 0)
        {
            if (tickets.ContainsKey(numero))
            {
                Console.WriteLine(tickets[numero]);
            }
            else
            {
                Console.WriteLine($"No existe ninguna operación con el número {numero}.");
            }
        }
    }

    static void MostrarInformeActividad(int[,] actividad, string[] servicios, string[] modalidades)
    {
        int totalGeneral = 0;

        Console.WriteLine("");
        Console.WriteLine("--- INFORME DE ACTIVIDAD ---");
        Console.WriteLine($"{"Servicio",-24} {modalidades[0],-10} {modalidades[1],-20} {"Total"}");
        Console.WriteLine("---------------------------------------------------------------");

        for (int fila = 0; fila < actividad.GetLength(0); fila++)
        {
            int totalServicio = 0;
            Console.Write($"{servicios[fila],-24} ");

            for (int columna = 0; columna < actividad.GetLength(1); columna++)
            {
                Console.Write($"{actividad[fila, columna],-10} ");
                totalServicio += actividad[fila, columna];
            }

            Console.WriteLine($"{totalServicio}");
            totalGeneral += totalServicio;
        }

        Console.WriteLine("---------------------------------------------------------------");
        Console.WriteLine("Totales por horario:");
        for (int columna = 0; columna < actividad.GetLength(1); columna++)
        {
            int totalHorario = 0;
            for (int fila = 0; fila < actividad.GetLength(0); fila++)
            {
                totalHorario += actividad[fila, columna];
            }
            Console.WriteLine($" - {modalidades[columna]}: {totalHorario}");
        }

        Console.WriteLine($"TOTAL GENERAL: {totalGeneral}");
    }

    static void MostrarDespedida(List<double> totales)
    {
        Console.WriteLine("");
        Console.WriteLine("Cerrando sistema Road Rescue. ¡Buen turno!");
        Console.WriteLine($"Operaciones realizadas: {totales.Count}");
        Console.WriteLine($"Total recaudado: {SumarTotales(totales).ToString("F2")} €");
    }
}
