using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaGestionAcademica
{
    /// <summary>
    /// Clase para gestionar alertas y recordatorios académicos
    /// </summary>
    public class SistemaAlertas
    {
        private GestorDatos gestorDatos;

        public SistemaAlertas(GestorDatos gestor)
        {
            gestorDatos = gestor;
        }

        public List<string> ObtenerAlertasProximas()
        {
            List<string> alertas = new List<string>();
            var evaluacionesProximas = gestorDatos.ObtenerEvaluacionesProximas(7);

            foreach (var evaluacion in evaluacionesProximas)
            {
                int dias = evaluacion.DiasRestantes();
                string urgencia = "";

                if (dias == 0)
                    urgencia = "¡HOY!";
                else if (dias == 1)
                    urgencia = "MAÑANA";
                else if (dias <= 3)
                    urgencia = $"¡URGENTE! En {dias} días";
                else
                    urgencia = $"En {dias} días";

                alertas.Add($"[{urgencia}] {evaluacion.Asignatura} - {evaluacion.TipoEvaluacion}: {evaluacion.Descripcion}");
            }

            return alertas;
        }

        public void MostrarAlertasInicio()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║         ALERTAS Y RECORDATORIOS                ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            Console.ResetColor();

            var alertas = ObtenerAlertasProximas();

            if (alertas.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ No tienes evaluaciones próximas en los próximos 7 días.");
                Console.ResetColor();
            }
            else
            {
                foreach (var alerta in alertas)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"⚠ {alerta}");
                    Console.ResetColor();
                }
            }

            Console.WriteLine();
        }

        public string GenerarMensajeRecordatorio()
        {
            var evaluacionesProximas = gestorDatos.ObtenerEvaluacionesProximas(7);
            
            if (evaluacionesProximas.Count == 0)
                return "No tienes evaluaciones próximas programadas.";

            string mensaje = "RECORDATORIO DE EVALUACIONES:\n\n";
            
            foreach (var evaluacion in evaluacionesProximas)
            {
                mensaje += $"- {evaluacion.Asignatura}\n";
                mensaje += $"  {evaluacion.TipoEvaluacion}: {evaluacion.Descripcion}\n";
                mensaje += $"  Fecha: {evaluacion.FechaEvaluacion.ToShortDateString()}\n";
                mensaje += $"  Días restantes: {evaluacion.DiasRestantes()}\n\n";
            }

            mensaje += "\n¡Prepárate con tiempo!\n";
            mensaje += "Sistema de Gestión Académica";

            return mensaje;
        }

        public List<string> ObtenerConsejosEstudio()
        {
            List<string> consejos = new List<string>
            {
                "📚 Organiza tu tiempo: Dedica al menos 2 horas diarias al estudio.",
                "✍️ Toma apuntes efectivos: Resume con tus propias palabras.",
                "🔄 Repasa regularmente: La repetición espaciada mejora la memoria.",
                "❓ Aclara dudas: No dejes pasar temas sin entender.",
                "👥 Estudia en grupo: El aprendizaje colaborativo es efectivo.",
                "💤 Descansa bien: Dormir 7-8 horas mejora la concentración.",
                "🎯 Establece metas: Define objetivos claros y alcanzables.",
                "📱 Evita distracciones: Usa apps de bloqueo durante el estudio.",
                "🧘 Toma descansos: Técnica Pomodoro: 25 min estudio, 5 min descanso.",
                "📝 Practica con ejercicios: La práctica hace al maestro."
            };

            Random random = new Random();
            return consejos.OrderBy(x => random.Next()).Take(3).ToList();
        }
    }
}
