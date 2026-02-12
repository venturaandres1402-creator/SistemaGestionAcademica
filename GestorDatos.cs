using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace SistemaGestionAcademica
{
    /// <summary>
    /// Clase para gestionar la persistencia de datos en JSON
    /// </summary>
    public class GestorDatos
    {
        private string archivoNotas = "notas.json";
        private string archivoEvaluaciones = "evaluaciones.json";

        public List<Nota> Notas { get; set; }
        public List<Evaluacion> Evaluaciones { get; set; }

        public GestorDatos()
        {
            Notas = new List<Nota>();
            Evaluaciones = new List<Evaluacion>();
            CargarDatos();
        }

        #region Gestión de Notas

        public void AgregarNota(Nota nota)
        {
            nota.Id = Notas.Count > 0 ? Notas.Max(n => n.Id) + 1 : 1;
            Notas.Add(nota);
            GuardarNotas();
        }

        public bool ActualizarNota(int id, Nota notaActualizada)
        {
            var nota = Notas.FirstOrDefault(n => n.Id == id);
            if (nota != null)
            {
                nota.Asignatura = notaActualizada.Asignatura;
                nota.Descripcion = notaActualizada.Descripcion;
                nota.Calificacion = notaActualizada.Calificacion;
                nota.Porcentaje = notaActualizada.Porcentaje;
                GuardarNotas();
                return true;
            }
            return false;
        }

        public bool EliminarNota(int id)
        {
            var nota = Notas.FirstOrDefault(n => n.Id == id);
            if (nota != null)
            {
                Notas.Remove(nota);
                GuardarNotas();
                return true;
            }
            return false;
        }

        public List<Nota> ObtenerNotas()
        {
            return Notas;
        }

        public List<Nota> ObtenerNotasPorAsignatura(string asignatura)
        {
            return Notas.Where(n => n.Asignatura.Equals(asignatura, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        #endregion

        #region Gestión de Evaluaciones

        public void AgregarEvaluacion(Evaluacion evaluacion)
        {
            evaluacion.Id = Evaluaciones.Count > 0 ? Evaluaciones.Max(e => e.Id) + 1 : 1;
            Evaluaciones.Add(evaluacion);
            GuardarEvaluaciones();
        }

        public bool EliminarEvaluacion(int id)
        {
            var evaluacion = Evaluaciones.FirstOrDefault(e => e.Id == id);
            if (evaluacion != null)
            {
                Evaluaciones.Remove(evaluacion);
                GuardarEvaluaciones();
                return true;
            }
            return false;
        }

        public List<Evaluacion> ObtenerEvaluaciones()
        {
            return Evaluaciones.OrderBy(e => e.FechaEvaluacion).ToList();
        }

        public List<Evaluacion> ObtenerEvaluacionesProximas(int dias)
        {
            return Evaluaciones
                .Where(e => e.DiasRestantes() >= 0 && e.DiasRestantes() <= dias)
                .OrderBy(e => e.FechaEvaluacion)
                .ToList();
        }

        #endregion

        #region Cálculos Académicos

        public double CalcularPromedioGeneral()
        {
            if (Notas.Count == 0) return 0;
            
            double sumaNotas = 0;
            double sumaPorcentajes = 0;

            foreach (var nota in Notas)
            {
                sumaNotas += nota.Calificacion * (nota.Porcentaje / 100);
                sumaPorcentajes += nota.Porcentaje;
            }

            if (sumaPorcentajes == 0) return 0;
            
            return (sumaNotas / sumaPorcentajes) * 100;
        }

        public double CalcularPromedioPorAsignatura(string asignatura)
        {
            var notasAsignatura = ObtenerNotasPorAsignatura(asignatura);
            if (notasAsignatura.Count == 0) return 0;

            double sumaNotas = 0;
            double sumaPorcentajes = 0;

            foreach (var nota in notasAsignatura)
            {
                sumaNotas += nota.Calificacion * (nota.Porcentaje / 100);
                sumaPorcentajes += nota.Porcentaje;
            }

            if (sumaPorcentajes == 0) return 0;

            return (sumaNotas / sumaPorcentajes) * 100;
        }

        public double CalcularNotaNecesaria(string asignatura, double promedioDeseado)
        {
            var notasAsignatura = ObtenerNotasPorAsignatura(asignatura);
            
            double sumaNotas = 0;
            double sumaPorcentajes = 0;

            foreach (var nota in notasAsignatura)
            {
                sumaNotas += nota.Calificacion * (nota.Porcentaje / 100);
                sumaPorcentajes += nota.Porcentaje;
            }

            double porcentajeRestante = 100 - sumaPorcentajes;

            if (porcentajeRestante <= 0) return 0;

            double notaNecesaria = ((promedioDeseado * 100) - (sumaNotas * 100)) / porcentajeRestante;

            return notaNecesaria;
        }

        public List<string> ObtenerAsignaturas()
        {
            return Notas.Select(n => n.Asignatura).Distinct().ToList();
        }

        #endregion

        #region Persistencia de Datos

        private void CargarDatos()
        {
            CargarNotas();
            CargarEvaluaciones();
        }

        private void CargarNotas()
        {
            if (File.Exists(archivoNotas))
            {
                try
                {
                    string json = File.ReadAllText(archivoNotas);
                    Notas = JsonConvert.DeserializeObject<List<Nota>>(json) ?? new List<Nota>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al cargar notas: {ex.Message}");
                    Notas = new List<Nota>();
                }
            }
        }

        private void CargarEvaluaciones()
        {
            if (File.Exists(archivoEvaluaciones))
            {
                try
                {
                    string json = File.ReadAllText(archivoEvaluaciones);
                    Evaluaciones = JsonConvert.DeserializeObject<List<Evaluacion>>(json) ?? new List<Evaluacion>();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al cargar evaluaciones: {ex.Message}");
                    Evaluaciones = new List<Evaluacion>();
                }
            }
        }

        private void GuardarNotas()
        {
            try
            {
                string json = JsonConvert.SerializeObject(Notas, Formatting.Indented);
                File.WriteAllText(archivoNotas, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar notas: {ex.Message}");
            }
        }

        private void GuardarEvaluaciones()
        {
            try
            {
                string json = JsonConvert.SerializeObject(Evaluaciones, Formatting.Indented);
                File.WriteAllText(archivoEvaluaciones, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar evaluaciones: {ex.Message}");
            }
        }

        #endregion
    }
}
