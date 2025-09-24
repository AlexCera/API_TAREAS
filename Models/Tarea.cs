using API_TAREAS.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_TAREAS.Models
{
    public class Tarea
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        [Required]
        public DateTime FechaCreacion { get; set; }

        [Required]
        public DateTime FechaVencimiento { get; set; }

        [Required]
        public EstadoTarea Estado { get; set; }

        // Clave foránea para la relación con Usuario
        [ForeignKey("IdUsuario")]
        public int IdUsuario { get; set; }

        // Propiedad para la relación con Usuario
        public Usuario? Usuario { get; set; }
    }
}
