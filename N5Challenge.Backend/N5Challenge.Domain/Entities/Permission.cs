using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace N5Challenge.Domain.Entities
{
    public class Permission
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NombreEmpleado { get; set; } = string.Empty;

        [Required]
        public string ApellidoEmpleado { get; set; } = string.Empty;

        [Required]
        public int TipoPermiso { get; set; }

        [ForeignKey("TipoPermiso")]
        public virtual PermissionType? PermissionType { get; set; }

        [Required]
        public DateTime FechaPermiso { get; set; }
    }
}
