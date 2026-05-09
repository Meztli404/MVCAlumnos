using System.ComponentModel.DataAnnotations;

namespace MVCAlumnos.Models.ViewModels
{
    // Modelo para mostrar en las listas
    public class UsuarioConRolViewModel
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
    }

    // Modelo para Crear (Requiere Contraseña)
    public class RegistroUsuarioViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un rol")]
        public string Rol { get; set; }
    }

    // NUEVO: Modelo para Editar (NO requiere contraseña)
    public class EditarUsuarioViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Debes seleccionar un rol")]
        public string Rol { get; set; }
    }
}