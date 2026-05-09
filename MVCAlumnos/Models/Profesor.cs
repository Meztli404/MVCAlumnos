using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCAlumnos.Models
{
    public class Profesor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del profesor es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Por favor, ingresa un formato de correo electrónico válido.")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "El teléfono debe tener entre 10 y 15 dígitos.")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "La licenciatura o grado de estudios es obligatorio.")]
        [StringLength(100)]
        public string Licenciatura { get; set; }

        // Ruta de la imagen guardada
        public string? FotoUrl { get; set; }

        // NUEVO: Propiedad para recibir el archivo
        [NotMapped]
        [Display(Name = "Subir Fotografía")]
        public IFormFile? FotoArchivo { get; set; }

        public List<Materia>? Materias { get; set; }
    }
}