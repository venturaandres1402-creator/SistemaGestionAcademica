using System;
using System.Collections.Generic;

namespace SistemaGestionAcademica
{
    /// <summary>
    /// Clase principal del Sistema de Gestión Académica
    /// </summary>
    class Program
    {
        private static GestorDatos gestorDatos;
        private static SistemaAlertas sistemaAlertas;
        private static ServicioNotificaciones servicioNotificaciones;
        private static GeneradorReportes generadorReportes;

        static void Main(string[] args)
        {
            // Inicializar componentes
            gestorDatos = new GestorDatos();
            sistemaAlertas = new SistemaAlertas(gestorDatos);
            servicioNotificaciones = new ServicioNotificaciones();
            generadorReportes = new GeneradorReportes(gestorDatos);

            // Mostrar alertas al inicio
            sistemaAlertas.MostrarAlertasInicio();
            Pausar();

            // Bucle principal del menú
            bool salir = false;
            while (!salir)
            {
                salir = MostrarMenuPrincipal();
            }

            Console.WriteLine("\n¡Gracias por usar el Sistema de Gestión Académica!");
            Console.WriteLine("¡Éxitos en tus estudios! 📚");
        }

        static bool MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║        SISTEMA DE GESTIÓN ACADÉMICA                    ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("  1. Gestión de Notas");
            Console.WriteLine("  2. Evaluaciones");
            Console.WriteLine("  3. Cálculos Académicos");
            Console.WriteLine("  4. Alertas y Recordatorios");
            Console.WriteLine("  5. Reportes Académicos");
            Console.WriteLine("  0. Salir");
            Console.WriteLine();
            Console.WriteLine("════════════════════════════════════════════════════════");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    MenuGestionNotas();
                    return false;
                case "2":
                    MenuEvaluaciones();
                    return false;
                case "3":
                    MenuCalculos();
                    return false;
                case "4":
                    MenuAlertas();
                    return false;
                case "5":
                    MenuReportes();
                    return false;
                case "0":
                    return true;
                default:
                    MostrarError("Opción inválida");
                    return false;
            }
        }

        #region Menú Gestión de Notas

        static void MenuGestionNotas()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║              GESTIÓN DE NOTAS                          ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("  1. Registrar nueva nota");
                Console.WriteLine("  2. Listar notas");
                Console.WriteLine("  3. Actualizar nota");
                Console.WriteLine("  4. Eliminar nota");
                Console.WriteLine("  0. Volver al menú principal");
                Console.WriteLine();
                Console.WriteLine("════════════════════════════════════════════════════════");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarNota();
                        break;
                    case "2":
                        ListarNotas();
                        break;
                    case "3":
                        ActualizarNota();
                        break;
                    case "4":
                        EliminarNota();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción inválida");
                        break;
                }
            }
        }

        static void RegistrarNota()
        {
            Console.Clear();
            Console.WriteLine("═══ REGISTRAR NUEVA NOTA ═══\n");

            try
            {
                Console.Write("Asignatura: ");
                string asignatura = Console.ReadLine();

                Console.Write("Descripción (ej: Examen Parcial, Tarea 1): ");
                string descripcion = Console.ReadLine();

                Console.Write("Calificación (0-10): ");
                double calificacion = Convert.ToDouble(Console.ReadLine());

                if (calificacion < 0 || calificacion > 10)
                {
                    MostrarError("La calificación debe estar entre 0 y 10");
                    return;
                }

                Console.Write("Porcentaje sobre nota final (%): ");
                double porcentaje = Convert.ToDouble(Console.ReadLine());

                if (porcentaje < 0 || porcentaje > 100)
                {
                    MostrarError("El porcentaje debe estar entre 0 y 100");
                    return;
                }

                Nota nota = new Nota(0, asignatura, descripcion, calificacion, porcentaje);
                gestorDatos.AgregarNota(nota);

                MostrarExito("Nota registrada exitosamente");
            }
            catch (Exception ex)
            {
                MostrarError($"Error al registrar nota: {ex.Message}");
            }
        }

        static void ListarNotas()
        {
            Console.Clear();
            Console.WriteLine("═══ LISTADO DE NOTAS ═══\n");

            var notas = gestorDatos.ObtenerNotas();

            if (notas.Count == 0)
            {
                Console.WriteLine("No hay notas registradas.");
            }
            else
            {
                foreach (var nota in notas)
                {
                    Console.WriteLine(nota.ToString());
                }

                Console.WriteLine($"\nTotal de notas: {notas.Count}");
            }

            Pausar();
        }

        static void ActualizarNota()
        {
            Console.Clear();
            Console.WriteLine("═══ ACTUALIZAR NOTA ═══\n");

            ListarNotas();

            try
            {
                Console.Write("\nIngrese el ID de la nota a actualizar: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("Nueva asignatura: ");
                string asignatura = Console.ReadLine();

                Console.Write("Nueva descripción: ");
                string descripcion = Console.ReadLine();

                Console.Write("Nueva calificación (0-10): ");
                double calificacion = Convert.ToDouble(Console.ReadLine());

                Console.Write("Nuevo porcentaje (%): ");
                double porcentaje = Convert.ToDouble(Console.ReadLine());

                Nota notaActualizada = new Nota(id, asignatura, descripcion, calificacion, porcentaje);

                if (gestorDatos.ActualizarNota(id, notaActualizada))
                {
                    MostrarExito("Nota actualizada exitosamente");
                }
                else
                {
                    MostrarError("No se encontró la nota con ese ID");
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error al actualizar nota: {ex.Message}");
            }
        }

        static void EliminarNota()
        {
            Console.Clear();
            Console.WriteLine("═══ ELIMINAR NOTA ═══\n");

            ListarNotas();

            try
            {
                Console.Write("\nIngrese el ID de la nota a eliminar: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("¿Está seguro? (S/N): ");
                string confirma = Console.ReadLine().ToUpper();

                if (confirma == "S")
                {
                    if (gestorDatos.EliminarNota(id))
                    {
                        MostrarExito("Nota eliminada exitosamente");
                    }
                    else
                    {
                        MostrarError("No se encontró la nota con ese ID");
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error al eliminar nota: {ex.Message}");
            }
        }

        #endregion

        #region Menú Evaluaciones

        static void MenuEvaluaciones()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║              GESTIÓN DE EVALUACIONES                   ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("  1. Registrar nueva evaluación");
                Console.WriteLine("  2. Listar evaluaciones");
                Console.WriteLine("  3. Eliminar evaluación");
                Console.WriteLine("  0. Volver al menú principal");
                Console.WriteLine();
                Console.WriteLine("════════════════════════════════════════════════════════");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarEvaluacion();
                        break;
                    case "2":
                        ListarEvaluaciones();
                        break;
                    case "3":
                        EliminarEvaluacion();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción inválida");
                        break;
                }
            }
        }

        static void RegistrarEvaluacion()
        {
            Console.Clear();
            Console.WriteLine("═══ REGISTRAR NUEVA EVALUACIÓN ═══\n");

            try
            {
                Console.Write("Asignatura: ");
                string asignatura = Console.ReadLine();

                Console.Write("Tipo de evaluación (Examen, Prueba, Proyecto, etc.): ");
                string tipo = Console.ReadLine();

                Console.Write("Descripción: ");
                string descripcion = Console.ReadLine();

                Console.Write("Fecha de evaluación (dd/mm/yyyy): ");
                DateTime fecha = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

                Console.Write("Porcentaje sobre nota final (%): ");
                double porcentaje = Convert.ToDouble(Console.ReadLine());

                Evaluacion evaluacion = new Evaluacion(0, asignatura, descripcion, fecha, tipo, porcentaje);
                gestorDatos.AgregarEvaluacion(evaluacion);

                MostrarExito("Evaluación registrada exitosamente");
            }
            catch (Exception ex)
            {
                MostrarError($"Error al registrar evaluación: {ex.Message}");
            }
        }

        static void ListarEvaluaciones()
        {
            Console.Clear();
            Console.WriteLine("═══ LISTADO DE EVALUACIONES ═══\n");

            var evaluaciones = gestorDatos.ObtenerEvaluaciones();

            if (evaluaciones.Count == 0)
            {
                Console.WriteLine("No hay evaluaciones registradas.");
            }
            else
            {
                foreach (var eval in evaluaciones)
                {
                    Console.WriteLine(eval.ToString());
                }

                Console.WriteLine($"\nTotal de evaluaciones: {evaluaciones.Count}");
            }

            Pausar();
        }

        static void EliminarEvaluacion()
        {
            Console.Clear();
            Console.WriteLine("═══ ELIMINAR EVALUACIÓN ═══\n");

            ListarEvaluaciones();

            try
            {
                Console.Write("\nIngrese el ID de la evaluación a eliminar: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.Write("¿Está seguro? (S/N): ");
                string confirma = Console.ReadLine().ToUpper();

                if (confirma == "S")
                {
                    if (gestorDatos.EliminarEvaluacion(id))
                    {
                        MostrarExito("Evaluación eliminada exitosamente");
                    }
                    else
                    {
                        MostrarError("No se encontró la evaluación con ese ID");
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error al eliminar evaluación: {ex.Message}");
            }
        }

        #endregion

        #region Menú Cálculos

        static void MenuCalculos()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║           CÁLCULOS ACADÉMICOS                          ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("  1. Calcular promedio general");
                Console.WriteLine("  2. Calcular promedio por asignatura");
                Console.WriteLine("  3. Estimar nota necesaria para aprobar");
                Console.WriteLine("  0. Volver al menú principal");
                Console.WriteLine();
                Console.WriteLine("════════════════════════════════════════════════════════");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        CalcularPromedioGeneral();
                        break;
                    case "2":
                        CalcularPromedioPorAsignatura();
                        break;
                    case "3":
                        EstimarNotaNecesaria();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción inválida");
                        break;
                }
            }
        }

        static void CalcularPromedioGeneral()
        {
            Console.Clear();
            Console.WriteLine("═══ PROMEDIO GENERAL ═══\n");

            double promedio = gestorDatos.CalcularPromedioGeneral();

            Console.WriteLine($"Promedio General: {promedio:F2}/10\n");

            if (promedio >= 8)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Estado: EXCELENTE 🌟");
            }
            else if (promedio >= 7)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Estado: APROBADO ✓");
            }
            else if (promedio >= 5)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Estado: EN RIESGO ⚠");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Estado: REPROBADO ✗");
            }
            Console.ResetColor();

            Pausar();
        }

        static void CalcularPromedioPorAsignatura()
        {
            Console.Clear();
            Console.WriteLine("═══ PROMEDIO POR ASIGNATURA ═══\n");

            var asignaturas = gestorDatos.ObtenerAsignaturas();

            if (asignaturas.Count == 0)
            {
                Console.WriteLine("No hay asignaturas registradas.");
            }
            else
            {
                Console.WriteLine("Asignaturas disponibles:");
                for (int i = 0; i < asignaturas.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {asignaturas[i]}");
                }

                Console.Write("\nSeleccione una asignatura: ");
                int seleccion = Convert.ToInt32(Console.ReadLine()) - 1;

                if (seleccion >= 0 && seleccion < asignaturas.Count)
                {
                    string asignatura = asignaturas[seleccion];
                    double promedio = gestorDatos.CalcularPromedioPorAsignatura(asignatura);

                    Console.WriteLine($"\nAsignatura: {asignatura}");
                    Console.WriteLine($"Promedio: {promedio:F2}/10");
                }
                else
                {
                    MostrarError("Selección inválida");
                }
            }

            Pausar();
        }

        static void EstimarNotaNecesaria()
        {
            Console.Clear();
            Console.WriteLine("═══ ESTIMAR NOTA NECESARIA ═══\n");

            var asignaturas = gestorDatos.ObtenerAsignaturas();

            if (asignaturas.Count == 0)
            {
                Console.WriteLine("No hay asignaturas registradas.");
                Pausar();
                return;
            }

            Console.WriteLine("Asignaturas disponibles:");
            for (int i = 0; i < asignaturas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {asignaturas[i]}");
            }

            try
            {
                Console.Write("\nSeleccione una asignatura: ");
                int seleccion = Convert.ToInt32(Console.ReadLine()) - 1;

                if (seleccion >= 0 && seleccion < asignaturas.Count)
                {
                    string asignatura = asignaturas[seleccion];

                    Console.Write("Promedio deseado (0-10): ");
                    double promedioDeseado = Convert.ToDouble(Console.ReadLine());

                    double notaNecesaria = gestorDatos.CalcularNotaNecesaria(asignatura, promedioDeseado);
                    double promedioActual = gestorDatos.CalcularPromedioPorAsignatura(asignatura);

                    Console.WriteLine($"\nAsignatura: {asignatura}");
                    Console.WriteLine($"Promedio actual: {promedioActual:F2}/10");
                    Console.WriteLine($"Promedio deseado: {promedioDeseado:F2}/10");
                    Console.WriteLine($"\nNota necesaria en evaluaciones restantes: {notaNecesaria:F2}/10");

                    if (notaNecesaria > 10)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n⚠ La nota necesaria supera 10. El objetivo es inalcanzable.");
                    }
                    else if (notaNecesaria < 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n✓ ¡Ya alcanzaste el promedio deseado!");
                    }
                    else if (notaNecesaria >= 7)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n⚠ Necesitarás un buen desempeño en las evaluaciones restantes.");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n✓ El objetivo es alcanzable con un esfuerzo moderado.");
                    }
                    Console.ResetColor();
                }
                else
                {
                    MostrarError("Selección inválida");
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }

            Pausar();
        }

        #endregion

        #region Menú Alertas

        static void MenuAlertas()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║         ALERTAS Y RECORDATORIOS                        ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("  1. Ver alertas próximas");
                Console.WriteLine("  2. Enviar recordatorio por email");
                Console.WriteLine("  3. Enviar recordatorio por SMS");
                Console.WriteLine("  4. Ver consejos de estudio");
                Console.WriteLine("  0. Volver al menú principal");
                Console.WriteLine();
                Console.WriteLine("════════════════════════════════════════════════════════");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        VerAlertasProximas();
                        break;
                    case "2":
                        EnviarRecordatorioEmail();
                        break;
                    case "3":
                        EnviarRecordatorioSMS();
                        break;
                    case "4":
                        VerConsejosEstudio();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción inválida");
                        break;
                }
            }
        }

        static void VerAlertasProximas()
        {
            Console.Clear();
            sistemaAlertas.MostrarAlertasInicio();
            Pausar();
        }

        static void EnviarRecordatorioEmail()
        {
            Console.Clear();
            Console.WriteLine("═══ ENVIAR RECORDATORIO POR EMAIL ═══\n");

            Console.Write("Ingrese el email del destinatario: ");
            string email = Console.ReadLine();

            string mensaje = sistemaAlertas.GenerarMensajeRecordatorio();
            servicioNotificaciones.EnviarEmail(email, "Recordatorio de Evaluaciones", mensaje);

            Pausar();
        }

        static void EnviarRecordatorioSMS()
        {
            Console.Clear();
            Console.WriteLine("═══ ENVIAR RECORDATORIO POR SMS ═══\n");

            Console.Write("Ingrese el número de teléfono (+593...): ");
            string telefono = Console.ReadLine();

            string mensaje = "¡Tienes evaluaciones próximas! Revisa el Sistema de Gestión Académica.";
            servicioNotificaciones.EnviarSMS(telefono, mensaje);

            Pausar();
        }

        static void VerConsejosEstudio()
        {
            Console.Clear();
            Console.WriteLine("═══ CONSEJOS DE ESTUDIO ═══\n");

            var consejos = sistemaAlertas.ObtenerConsejosEstudio();

            foreach (var consejo in consejos)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(consejo);
                Console.ResetColor();
                Console.WriteLine();
            }

            Pausar();
        }

        #endregion

        #region Menú Reportes

        static void MenuReportes()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("╔════════════════════════════════════════════════════════╗");
                Console.WriteLine("║           REPORTES ACADÉMICOS                          ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine();
                Console.WriteLine("  1. Ver reporte en pantalla");
                Console.WriteLine("  2. Guardar reporte en archivo TXT");
                Console.WriteLine("  3. Simular impresión de reporte");
                Console.WriteLine("  0. Volver al menú principal");
                Console.WriteLine();
                Console.WriteLine("════════════════════════════════════════════════════════");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        generadorReportes.MostrarReporte();
                        Pausar();
                        break;
                    case "2":
                        generadorReportes.GuardarReporteTXT();
                        Pausar();
                        break;
                    case "3":
                        generadorReportes.SimularImpresion();
                        Pausar();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción inválida");
                        break;
                }
            }
        }

        #endregion

        #region Utilidades

        static void MostrarExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ {mensaje}");
            Console.ResetColor();
            Pausar();
        }

        static void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n✗ {mensaje}");
            Console.ResetColor();
            Pausar();
        }

        static void Pausar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        #endregion
    }
}
