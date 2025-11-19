using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PermissionManagement.Application.DTOs;
using PermissionManagement.Application.Interfaces;
using System.Text.Json;

namespace PermissionManagement.Infrastructure.Services;

public class KafkaProducer : IKafkaProducer, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaProducer> _logger;
    private const string TopicName = "permission-operations";

    public KafkaProducer(IConfiguration configuration, ILogger<KafkaProducer> logger)
    {
        _logger = logger;
        
        var bootstrapServers = configuration["Kafka:BootstrapServers"];
        if (string.IsNullOrWhiteSpace(bootstrapServers))
        {
            _logger.LogWarning("Kafka:BootstrapServers not configured, using default: localhost:9092");
            bootstrapServers = "localhost:9092";
        }

        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            ClientId = "permission-api-producer",
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageSendMaxRetries = 3
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
        _logger.LogInformation("Kafka producer initialized with servers: {Servers}", bootstrapServers);
    }

    public async Task ProduceAsync(KafkaOperationDto operation)
    {
        try
        {
            _logger.LogDebug("Producing message to Kafka - Operation: {Operation}, Id: {Id}", 
                operation.NombreOperacion, operation.Id);

            var message = new Message<string, string>
            {
                Key = operation.Id.ToString(),
                Value = JsonSerializer.Serialize(operation)
            };

            var result = await _producer.ProduceAsync(TopicName, message);
            
            _logger.LogInformation("Message produced successfully - Topic: {Topic}, Partition: {Partition}, Offset: {Offset}",
                result.Topic, result.Partition.Value, result.Offset.Value);
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError(ex, "Failed to produce message to Kafka - Operation: {Operation}, Error: {Error}",
                operation.NombreOperacion, ex.Error.Reason);
            throw new InvalidOperationException($"Failed to publish message to Kafka: {ex.Error.Reason}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error producing message to Kafka - Operation: {Operation}",
                operation.NombreOperacion);
            throw;
        }
    }

    public void Dispose()
    {
        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
    }
}
