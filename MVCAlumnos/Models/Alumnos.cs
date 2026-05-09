using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCAlumnos.Models
{
    public class Alumnos
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del alumno es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La carrera es obligatoria.")]
        [StringLength(50, ErrorMessage = "La carrera no puede tener más de 50 caracteres.")]
        public string Carrera { get; set; }

        [Required(ErrorMessage = "El semestre es obligatorio.")]
        [Range(1, 12, ErrorMessage = "El semestre debe ser un número entre 1 y 12.")]
        public int Semestre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Debe ser un correo válido (ejemplo@correo.com).")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "El teléfono solo debe contener números.")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "El teléfono debe tener entre 10 y 15 dígitos.")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        // Mantenemos esta propiedad para guardar la RUTA en la BD (ej. /images/juan.jpg)
        public string? FotoUrl { get; set; }

        // NUEVO: Esta propiedad recibe el archivo del formulario, pero no se guarda en la base de datos
        [NotMapped]
        [Display(Name = "Subir Fotografía")]
        public IFormFile? FotoArchivo { get; set; }

        public List<AlumnoMateria>? AlumnoMaterias { get; set; }
    }
}