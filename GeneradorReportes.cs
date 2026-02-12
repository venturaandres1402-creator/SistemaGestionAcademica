using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SistemaGestionAcademica
{
    /// <summary>
    /// Clase para generar reportes académicos
    /// </summary>
    public class GeneradorReportes
    {
        private GestorDatos gestorDatos;

        public GeneradorReportes(GestorDatos gestor)
        {
            gestorDatos = gestor;
        }

        public string GenerarReporteCompleto()
        {
            StringBuilder reporte = new StringBuilder();

            reporte.AppendLine("╔═══════════════════════════════════════════════════════════╗");
            reporte.AppendLine("║          REPORTE ACADÉMICO DEL ESTUDIANTE                 ║");
            reporte.AppendLine("╚═══════════════════════════════════════════════════════════╝");
            reporte.AppendLine();
            reporte.AppendLine($"Fecha del reporte: {DateTime.Now:dd/MM/yyyy HH:mm}");
            reporte.AppendLine($"Semestre: {DateTime.Now.Year} - {(DateTime.Now.Month <= 6 ? "I" : "II")}");
            reporte.AppendLine();

            // Promedio General
            reporte.AppendLine("───────────────────────────────────────────────────────────");
            reporte.AppendLine("  RENDIMIENTO GENERAL");
            reporte.AppendLine("───────────────────────────────────────────────────────────");
            
            double promedioGeneral = gestorDatos.CalcularPromedioGeneral();
            reporte.AppendLine($"Promedio General: {promedioGeneral:F2}/10");
            
            string estado = promedioGeneral >= 7 ? "APROBADO" : 
                           promedioGeneral >= 5 ? "EN RIESGO" : "REPROBADO";
            
            reporte.AppendLine($"Estado Académico: {estado}");
            reporte.AppendLine();

            // Notas por Asignatura
            var asignaturas = gestorDatos.ObtenerAsignaturas();
            
            if (asignaturas.Count > 0)
            {
                reporte.AppendLine("───────────────────────────────────────────────────────────");
                reporte.AppendLine("  DETALLE POR ASIGNATURA");
                reporte.AppendLine("───────────────────────────────────────────────────────────");
                reporte.AppendLine();

                foreach (var asignatura in asignaturas)
                {
                    double promedio = gestorDatos.CalcularPromedioPorAsignatura(asignatura);
                    var notas = gestorDatos.ObtenerNotasPorAsignatura(asignatura);
                    
                    reporte.AppendLine($"▶ {asignatura.ToUpper()}");
                    reporte.AppendLine($"  Promedio: {promedio:F2}/10");
                    reporte.AppendLine($"  Evaluaciones registradas: {notas.Count}");
                    
                    foreach (var nota in notas)
                    {
                        reporte.AppendLine($"    • {nota.Descripcion}: {nota.Calificacion}/10 ({nota.Porcentaje}%)");
                    }
                    
                    reporte.AppendLine();
                }
            }

            // Evaluaciones Próximas
            var evaluaciones = gestorDatos.ObtenerEvaluacionesProximas(30);
            
            if (evaluaciones.Count > 0)
            {
                reporte.AppendLine("───────────────────────────────────────────────────────────");
                reporte.AppendLine("  EVALUACIONES PRÓXIMAS (30 días)");
                reporte.AppendLine("───────────────────────────────────────────────────────────");
                reporte.AppendLine();

                foreach (var eval in evaluaciones)
                {
                    reporte.AppendLine($"▶ {eval.FechaEvaluacion:dd/MM/yyyy} - {eval.Asignatura}");
                    reporte.AppendLine($"  {eval.TipoEvaluacion}: {eval.Descripcion}");
                    reporte.AppendLine($"  Días restantes: {eval.DiasRestantes()}");
                    reporte.AppendLine();
                }
            }

            // Observaciones
            reporte.AppendLine("───────────────────────────────────────────────────────────");
            reporte.AppendLine("  OBSERVACIONES Y RECOMENDACIONES");
            reporte.AppendLine("───────────────────────────────────────────────────────────");
            reporte.AppendLine();

            if (promedioGeneral >= 8)
            {
                reporte.AppendLine("✓ Excelente rendimiento académico. ¡Continúa así!");
            }
            else if (promedioGeneral >= 7)
            {
                reporte.AppendLine("✓ Buen rendimiento. Sigue esforzándote.");
            }
            else if (promedioGeneral >= 5)
            {
                reporte.AppendLine("⚠ Rendimiento regular. Se recomienda mayor dedicación.");
            }
            else
            {
                reporte.AppendLine("⚠ Rendimiento bajo. Es necesario mejorar urgentemente.");
            }

            reporte.AppendLine();
            reporte.AppendLine("───────────────────────────────────────────────────────────");
            reporte.AppendLine("Sistema de Gestión Académica - Versión 1.0");
            reporte.AppendLine("═══════════════════════════════════════════════════════════");

            return reporte.ToString();
        }

        public void MostrarReporte()
        {
            Console.Clear();
            Console.WriteLine(GenerarReporteCompleto());
        }

        public bool GuardarReporteTXT()
        {
            try
            {
                string nombreArchivo = $"Reporte_Academico_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string reporte = GenerarReporteCompleto();
                
                File.WriteAllText(nombreArchivo, reporte, Encoding.UTF8);
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ Reporte guardado exitosamente: {nombreArchivo}");
                Console.ResetColor();
                
                return true;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n✗ Error al guardar reporte: {ex.Message}");
                Console.ResetColor();
                return false;
            }
        }

        public void SimularImpresion()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║     SIMULACIÓN DE IMPRESIÓN DE REPORTE         ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            
            Console.WriteLine("Enviando documento a la impresora...");
            System.Threading.Thread.Sleep(1000);
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ Documento enviado a la cola de impresión");
            Console.ResetColor();
            
            Console.WriteLine("\nNOTA: En una aplicación Windows Forms, utilizarías:");
            Console.WriteLine("  - PrintDocument");
            Console.WriteLine("  - PrintDialog");
            Console.WriteLine("  - PrintPreviewDialog");
        }
    }
}
