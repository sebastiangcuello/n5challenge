using System;
using System.ComponentModel.DataAnnotations;

namespace N5Challenge.Application.DTOs
{
    public class PermissionDto
    {
        public int Id { get; set; }
        
        [Display(Name = "Employee Name")]
        public string NombreEmpleado { get; set; } = string.Empty;
        
        [Display(Name = "Employee Surname")]
        public string ApellidoEmpleado { get; set; } = string.Empty;
        
        [Display(Name = "Permission Type")]
        public int TipoPermiso { get; set; }
        
        public PermissionTypeDto? PermissionType { get; set; }
        
        [Display(Name = "Permission Date")]
        public DateTime FechaPermiso { get; set; }
    }

    public class PermissionTypeDto
    {
        public int Id { get; set; }
        
        [Display(Name = "Description")]
        public string Descripcion { get; set; } = string.Empty;
    }

    public class CreatePermissionDto
    {
        [Display(Name = "Employee Name")]
        public string NombreEmpleado { get; set; } = string.Empty;
        
        [Display(Name = "Employee Surname")]
        public string ApellidoEmpleado { get; set; } = string.Empty;
        
        [Display(Name = "Permission Type")]
        public int TipoPermiso { get; set; }
        
        [Display(Name = "Permission Date")]
        public DateTime FechaPermiso { get; set; }
    }

    public class UpdatePermissionDto
    {
        [Display(Name = "Identifier")]
        public int Id { get; set; }
        
        [Display(Name = "Employee Name")]
        public string NombreEmpleado { get; set; } = string.Empty;
        
        [Display(Name = "Employee Surname")]
        public string ApellidoEmpleado { get; set; } = string.Empty;
        
        [Display(Name = "Permission Type")]
        public int TipoPermiso { get; set; }
        
        [Display(Name = "Permission Date")]
        public DateTime FechaPermiso { get; set; }
    }
}