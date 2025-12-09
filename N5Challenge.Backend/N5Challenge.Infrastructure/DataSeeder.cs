using N5Challenge.Domain.Entities;
using N5Challenge.Infrastructure.Data;

namespace N5Challenge.Infrastructure
{
    public static class DataSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            SeedPermissionTypes(context);
            SeedPermissions(context);
        }

        private static void SeedPermissionTypes(ApplicationDbContext context)
        {
            if (context.PermissionTypes.Any()) return;

            var permissionTypes = new List<PermissionType>
            {
                new() { Descripcion = "Vacaciones" },
                new() { Descripcion = "Licencia por enfermedad" },
                new() { Descripcion = "Licencia por maternidad" },
                new() { Descripcion = "Licencia por paternidad" },
                new() { Descripcion = "Día personal" },
                new() { Descripcion = "Trabajo remoto" },
                new() { Descripcion = "Capacitación" },
                new() { Descripcion = "Licencia sin goce de sueldo" },
                new() { Descripcion = "Permiso por examen" },
                new() { Descripcion = "Permiso por fallecimiento familiar" }
            };

            context.PermissionTypes.AddRange(permissionTypes);
            context.SaveChanges();
        }

        private static void SeedPermissions(ApplicationDbContext context)
        {
            if (context.Permissions.Any()) return;

            var permissions = new List<Permission>
            {
                new()
                {
                    NombreEmpleado = "Juan",
                    ApellidoEmpleado = "García",
                    TipoPermiso = 1, // Vacaciones
                    FechaPermiso = DateTime.Now.AddDays(-30)
                },
                new()
                {
                    NombreEmpleado = "María",
                    ApellidoEmpleado = "López",
                    TipoPermiso = 2, // Licencia por enfermedad
                    FechaPermiso = DateTime.Now.AddDays(-15)
                },
                new()
                {
                    NombreEmpleado = "Carlos",
                    ApellidoEmpleado = "Rodríguez",
                    TipoPermiso = 6, // Trabajo remoto
                    FechaPermiso = DateTime.Now.AddDays(-7)
                },
                new()
                {
                    NombreEmpleado = "Sebastián",
                    ApellidoEmpleado = "Cuello",
                    TipoPermiso = 1, // Vacaciones
                    FechaPermiso = DateTime.Now.AddDays(7)
                }
            };

            context.Permissions.AddRange(permissions);
            context.SaveChanges();
        }
    }
}