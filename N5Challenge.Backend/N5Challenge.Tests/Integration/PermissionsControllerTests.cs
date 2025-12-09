using FluentAssertions;
using N5Challenge.Application.DTOs;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using System.Collections.Generic;
using System;

namespace N5Challenge.Tests.Integration
{
    public class PermissionsControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly CustomWebApplicationFactory<Program> _factory;

        public PermissionsControllerTests(CustomWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task CreatePermission_ShouldPersistData_WhenInputIsValid()
        {
            var client = _factory.CreateClient();
            var permissionDto = new CreatePermissionDto
            {
                NombreEmpleado = "Integration",
                ApellidoEmpleado = "Test",
                TipoPermiso = 1,
                FechaPermiso = DateTime.Now
            };

            var response = await client.PostAsJsonAsync("/api/permissions", permissionDto);

            response.EnsureSuccessStatusCode(); 
            var createdPermission = await response.Content.ReadFromJsonAsync<PermissionDto>();
            createdPermission.Should().NotBeNull();
            createdPermission.NombreEmpleado.Should().Be("Integration");
        }

        [Fact]
        public async Task UpdatePermission_ShouldModifyExistingRecord_WhenIdExists()
        {
            var client = _factory.CreateClient();
            
            var createDto = new CreatePermissionDto
            {
                NombreEmpleado = "ToModify",
                ApellidoEmpleado = "User",
                TipoPermiso = 1,
                FechaPermiso = System.DateTime.Now
            };
            var createResponse = await client.PostAsJsonAsync("/api/permissions", createDto);
            createResponse.EnsureSuccessStatusCode();
            var created = await createResponse.Content.ReadFromJsonAsync<PermissionDto>();
            created.Should().NotBeNull();
            
            var modifyDto = new UpdatePermissionDto
            {
                Id = created!.Id,
                NombreEmpleado = "Modified",
                ApellidoEmpleado = "User",
                TipoPermiso = 2,
                FechaPermiso = System.DateTime.Now
            };

            var response = await client.PutAsJsonAsync($"/api/permissions/{created!.Id}", modifyDto);

            response.EnsureSuccessStatusCode();
            var modifiedPermission = await response.Content.ReadFromJsonAsync<PermissionDto>();
            modifiedPermission.Should().NotBeNull();
            modifiedPermission!.NombreEmpleado.Should().Be("Modified");
            modifiedPermission.TipoPermiso.Should().Be(2); 
        }

        [Fact]
        public async Task GetPermissions_ShouldReturnListOfPermissions()
        {
            var client = _factory.CreateClient();

            var permission1 = new CreatePermissionDto 
            { 
                NombreEmpleado = "User1", 
                ApellidoEmpleado = "Last1", 
                TipoPermiso = 1, 
                FechaPermiso = System.DateTime.Now 
            };
            var permission2 = new CreatePermissionDto 
            { 
                NombreEmpleado = "User2", 
                ApellidoEmpleado = "Last2", 
                TipoPermiso = 1, 
                FechaPermiso = System.DateTime.Now 
            };

            await client.PostAsJsonAsync("/api/permissions", permission1);
            await client.PostAsJsonAsync("/api/permissions", permission2);

            var response = await client.GetAsync("/api/permissions");

            response.EnsureSuccessStatusCode();
            var permissions = await response.Content.ReadFromJsonAsync<IEnumerable<PermissionDto>>();
            permissions.Should().NotBeNull();
            permissions.Should().HaveCountGreaterThanOrEqualTo(2);
            permissions.Should().Contain(p => p.NombreEmpleado == "User1");
            permissions.Should().Contain(p => p.NombreEmpleado == "User2");
        }
    }
}
