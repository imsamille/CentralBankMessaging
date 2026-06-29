using ProducerAPI.Models;
using ProducerAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Habilita CORS para o seu Frontend conseguir chamar as APIs de portas diferentes sem bloqueio
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Registra o serviço que publica mensagens no RabbitMQ
builder.Services.AddScoped<RabbitPublisher>();

var app = builder.Build();

// Ativa o CORS no pipeline da aplicação
app.UseCors("AllowAll");

// Lê a identidade do banco injetada pelo Docker (Se não achar, usa o padrão BankA para testes locais)
var bankName = Environment.GetEnvironmentVariable("BANK_NAME") ?? "BankA";

// Endpoint de Health Check para provar o isolamento de processos na arguição
app.MapGet("/health", () => Results.Ok(new { status = "OK", bank = bankName, timestamp = DateTime.UtcNow }));

// Endpoint principal de envio de PIX
app.MapPost("/api/transactions", (PixRequestDTO dto, RabbitPublisher publisher) =>
{
    if (dto.Amount <= 0) return Results.BadRequest("Valor deve ser maior que zero.");

    // Monta o JSON oficial exigido pelo PDF (Item 4)
    var transaction = new Transaction
    {
        TransactionId = "TX" + Guid.NewGuid().ToString()[..6].ToUpper(),
        Timestamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
        SenderBank = bankName, // Identidade protegida da API via Docker
        ReceiverBank = dto.ReceiverBank,
        SenderAccount = dto.SenderAccount,
        ReceiverAccount = dto.ReceiverAccount,
        Amount = dto.Amount
    };

    try
    {
        publisher.PublishTransaction(transaction);
        return Results.Ok(new { message = "PIX enviado com sucesso", transactionId = transaction.TransactionId });
    }
    catch (Exception ex)
    {
        return Results.StatusCode(500, $"Erro ao conectar no Broker: {ex.Message}");
    }
});

app.Run();