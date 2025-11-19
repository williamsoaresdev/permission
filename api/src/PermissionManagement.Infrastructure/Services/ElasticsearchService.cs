using Elastic.Clients.Elasticsearch;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Interfaces;

namespace PermissionManagement.Infrastructure.Services;

public class ElasticsearchService : IElasticsearchService
{
    private readonly ElasticsearchClient _client;
    private readonly ILogger<ElasticsearchService> _logger;
    private const string IndexName = "permissions";

    public ElasticsearchService(IConfiguration configuration, ILogger<ElasticsearchService> logger)
    {
        _logger = logger;
        
        var uri = configuration["Elasticsearch:Uri"];
        if (string.IsNullOrWhiteSpace(uri))
        {
            _logger.LogWarning("Elasticsearch:Uri not configured, using default: http://localhost:9200");
            uri = "http://localhost:9200";
        }

        var settings = new ElasticsearchClientSettings(new Uri(uri))
            .DefaultIndex(IndexName)
            .EnableDebugMode()
            .PrettyJson();

        _client = new ElasticsearchClient(settings);
        _logger.LogInformation("Elasticsearch client initialized with URI: {Uri}", uri);
    }

    public async Task IndexPermissionAsync(PermissionDto permission)
    {
        try
        {
            _logger.LogDebug("Indexing permission to Elasticsearch - Id: {Id}, Employee: {Name} {LastName}",
                permission.Id, permission.NombreEmpleado, permission.ApellidoEmpleado);

            var response = await _client.IndexAsync(permission, idx => idx
                .Index(IndexName)
                .Id(permission.Id.ToString()));

            if (!response.IsValidResponse)
            {
                _logger.LogError("Failed to index permission - Id: {Id}, Error: {Error}",
                    permission.Id, response.DebugInformation);
                throw new InvalidOperationException($"Failed to index permission: {response.DebugInformation}");
            }

            _logger.LogInformation("Permission indexed successfully - Id: {Id}, Index: {Index}",
                permission.Id, IndexName);
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            _logger.LogError(ex, "Unexpected error indexing permission - Id: {Id}", permission.Id);
            throw new InvalidOperationException($"Failed to index permission to Elasticsearch: {ex.Message}", ex);
        }
    }
}
