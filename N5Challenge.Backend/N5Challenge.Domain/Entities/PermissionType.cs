using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace N5Challenge.Domain.Entities
{
    public class PermissionType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        // Navigation property
        public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    }
}
