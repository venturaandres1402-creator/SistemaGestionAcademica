using System;

namespace SistemaGestionAcademica
{
    /// <summary>
    /// Clase que representa una evaluación futura
    /// </summary>
    [Serializable]
    public class Evaluacion
    {
        public int Id { get; set; }
        public string Asignatura { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaEvaluacion { get; set; }
        public string TipoEvaluacion { get; set; }
        public double Porcentaje { get; set; }

        public Evaluacion()
        {
            FechaEvaluacion = DateTime.Now;
        }

        public Evaluacion(int id, string asignatura, string descripcion, DateTime fecha, string tipo, double porcentaje)
        {
            Id = id;
            Asignatura = asignatura;
            Descripcion = descripcion;
            FechaEvaluacion = fecha;
            TipoEvaluacion = tipo;
            Porcentaje = porcentaje;
        }

        public int DiasRestantes()
        {
            return (FechaEvaluacion - DateTime.Now).Days;
        }

        public override string ToString()
        {
            int dias = DiasRestantes();
            string mensaje = dias >= 0 ? $"(Faltan {dias} días)" : $"(Vencida hace {Math.Abs(dias)} días)";
            return $"[{Id}] {Asignatura} - {TipoEvaluacion}: {Descripcion} - {FechaEvaluacion.ToShortDateString()} {mensaje}";
        }
    }
}
