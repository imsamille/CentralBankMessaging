// Organiza o código dentro do agrupamento lógico da API
namespace ProducerAPI.Models;

// Define a classe que representa a estrutura completa da transação PIX
public class Transaction
{
    // Identificador único da transação (ex: TX123456)
    public string TransactionId { get; set; } = string.Empty;
    
    // Data e hora em que o PIX foi gerado (formato ISO)
    public string Timestamp { get; set; } = string.Empty;
    
    // Nome do banco que está enviando o dinheiro (injetado via Docker)
    public string SenderBank { get; set; } = string.Empty;
    
    // Nome do banco que vai receber o dinheiro
    public string ReceiverBank { get; set; } = string.Empty;
    
    // Número da conta de origem de onde sai o valor
    public string SenderAccount { get; set; } = string.Empty;
    
    // Número da conta de destino para onde vai o valor
    public string ReceiverAccount { get; set; } = string.Empty;
    
    // Valor monetário do PIX (com casas decimais)
    public decimal Amount { get; set; }
}