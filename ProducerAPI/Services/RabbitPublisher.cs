using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using ProducerAPI.Models;

namespace ProducerAPI.Services;

public class RabbitPublisher
{
    private readonly IConfiguration _configuration;

    public RabbitPublisher(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // Mudamos para 'async Task' para suportar a nova versão do RabbitMQ
    public async Task PublishTransaction(Transaction transaction)
    {
        var host = _configuration["RabbitMQ:Host"] ?? "localhost";
        
        var factory = new ConnectionFactory { HostName = host };
        
        // Na V7+, o correto é CreateConnectionAsync()
        using var connection = await factory.CreateConnectionAsync();
        
        // Na V7+, o correto é CreateChannelAsync()
        using var channel = await connection.CreateChannelAsync();

        // Na V7+, ExchangeDeclareAsync com await
        await channel.ExchangeDeclareAsync(exchange: "pix.exchange", type: ExchangeType.Direct, durable: true);

        var json = JsonSerializer.Serialize(transaction);
        var body = Encoding.UTF8.GetBytes(json);

        // Na V7+, BasicPublishAsync com await
        await channel.BasicPublishAsync(
            exchange: "pix.exchange",
            routingKey: "transaction.created",
            body: body
        );
    }
}