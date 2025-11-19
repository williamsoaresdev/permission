using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using PermissionManagement.Application.Commands;
using System.Net;
using System.Net.Http.Json;

namespace PermissionManagement.IntegrationTests;

public class PermissionsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PermissionsControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task RequestPermission_ShouldReturnCreated()
    {
        var command = new RequestPermissionCommand
        {
            NombreEmpleado = "Integration",
            ApellidoEmpleado = "Test",
            TipoPermiso = 1,
            FechaPermiso = DateTime.Now
        };

        var response = await _client.PostAsJsonAsync("/api/permissions/request", command);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetPermissions_ShouldReturnOk()
    {
        var response = await _client.GetAsync("/api/permissions");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ModifyPermission_WithInvalidId_ShouldReturnNotFound()
    {
        var command = new ModifyPermissionCommand
        {
            Id = 99999,
            NombreEmpleado = "Modified",
            ApellidoEmpleado = "Test",
            TipoPermiso = 1,
            FechaPermiso = DateTime.Now
        };

        var response = await _client.PutAsJsonAsync("/api/permissions/modify", command);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
