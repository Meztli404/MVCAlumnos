using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MVCAlumnos.Models
{
    public class Materia
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la materia es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        public string Nombre { get; set; }

        // Validación con Range para los créditos (Reto 3)
        [Required(ErrorMessage = "Los créditos son obligatorios.")]
        [Range(1, 20, ErrorMessage = "Los créditos de la materia deben estar entre 1 y 20.")]
        public int Creditos { get; set; }

        public List<AlumnoMateria>? AlumnoMaterias { get; set; }

        // Relación: Esta materia pertenece a un Profesor (Reto 1)
        // Lo hacemos "int?" (nullable) para que las materias que ya creaste en tu BD no den error
        public int? ProfesorId { get; set; }
        public Profesor? Profesor { get; set; }
    }
}