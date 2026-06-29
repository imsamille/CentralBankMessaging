// Organiza o código dentro do agrupamento lógico da API
namespace ProducerAPI.Models;

// Define um Record (objeto imutável e leve) usado para receber os dados vindos do Frontend
public record PixRequestDTO(
    string ReceiverBank,     // Nome do banco de destino selecionado pelo usuário
    string SenderAccount,    // Número da conta que está enviando o PIX
    string ReceiverAccount,  // Número da conta que receberá o valor
    decimal Amount           // Valor financeiro que o usuário deseja transferir
);