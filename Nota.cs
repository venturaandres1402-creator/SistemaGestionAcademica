using System;

namespace SistemaGestionAcademica
{
    /// <summary>
    /// Clase que representa una nota académica
    /// </summary>
    [Serializable]
    public class Nota
    {
        public int Id { get; set; }
        public string Asignatura { get; set; }
        public string Descripcion { get; set; }
        public double Calificacion { get; set; }
        public DateTime Fecha { get; set; }
        public double Porcentaje { get; set; }

        public Nota()
        {
            Fecha = DateTime.Now;
        }

        public Nota(int id, string asignatura, string descripcion, double calificacion, double porcentaje)
        {
            Id = id;
            Asignatura = asignatura;
            Descripcion = descripcion;
            Calificacion = calificacion;
            Porcentaje = porcentaje;
            Fecha = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{Id}] {Asignatura} - {Descripcion}: {Calificacion}/10 ({Porcentaje}%) - {Fecha.ToShortDateString()}";
        }
    }
}
