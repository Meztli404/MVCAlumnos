using MVCAlumnos.Models;
namespace MVCAlumnos.Models
{
    public class AlumnoMateria
    {
        public int AlumnoId { get; set; }
        public Alumnos? Alumno { get; set; }

        public int MateriaId { get; set; }
        public Materia? Materia { get; set; }
    }
}
