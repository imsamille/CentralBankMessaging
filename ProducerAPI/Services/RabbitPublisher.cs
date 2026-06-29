using System.Text; // Permite trabalhar com codificação de texto (UTF8)
using System.Text.Json; // Habilita a conversão de objetos C# para strings JSON
using RabbitMQ.Client; // Importa a biblioteca oficial do RabbitMQ para C#
using ProducerAPI.Models; // Permite o uso da classe Transaction criada nos Models

namespace ProducerAPI.Services; // Organiza a classe dentro da pasta de serviços da API

public class RabbitPublisher
{
    // Variável interna para armazenar as configurações da aplicação (.json ou ambiente)
    private readonly IConfiguration _configuration;

    // Construtor que recebe as configurações via injeção de dependência do .NET
    public RabbitPublisher(IConfiguration configuration)
    {
        _configuration = configuration; // Guarda a configuração na variável interna
    }

    // Método principal que recebe a transação montada e a envia para o Message Broker
    public void PublishTransaction(Transaction transaction)
    {
        // Recupera o endereço do RabbitMQ configurado ou usa "localhost" por padrão
        var host = _configuration["RabbitMQ:Host"] ?? "localhost";
        
        // Cria o objeto de fábrica especificando onde o RabbitMQ está rodando
        var factory = new ConnectionFactory { HostName = host };
        
        // Abre uma conexão física de rede com o servidor do RabbitMQ (gerencia o ciclo de vida com 'using')
        using var connection = factory.CreateConnection();
        
        // Abre um canal lógico de comunicação dentro da conexão física estabelecida
        using var channel = connection.CreateModel();

        // Garante que a Direct Exchange exista no RabbitMQ; se não existir, ela é criada como durável
        channel.ExchangeDeclare(exchange: "pix.exchange", type: ExchangeType.Direct, durable: true);

        // Transforma o objeto da transação C# em uma string de texto formatada em JSON
        var json = JsonSerializer.Serialize(transaction);
        
        // Converte a string JSON em um array de bytes (formato binário exigido pelo RabbitMQ)
        var body = Encoding.UTF8.GetBytes(json);

        // Despacha os bytes diretamente para a Exchange usando a Routing Key definida
        channel.BasicPublish(
            exchange: "pix.exchange",          // Nome da central de roteamento (Exchange)
            routingKey: "transaction.created", // Rota que vincula a mensagem à fila correta
            basicProperties: null,             // Propriedades adicionais da mensagem (vazio)
            body: body                         // O conteúdo binário da transação de fato
        );
    }
}