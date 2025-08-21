using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using VendasService.Messages;

namespace VendasService.RabbitMQ
{
    public class EstoquePublisher
    {
        private readonly IConfiguration _config;

        public EstoquePublisher(IConfiguration config)
        {
            _config = config;
        }

        public void PublicarPedido(PedidoMessage pedido)
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _config["RabbitMQ:Host"],
                    UserName = _config["RabbitMQ:User"],
                    Password = _config["RabbitMQ:Password"]
                };

                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();

                channel.QueueDeclare(
                    queue: "estoque_atualizacao",
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null
                );

                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(pedido));

                channel.BasicPublish(
                    exchange: "",
                    routingKey: "estoque_atualizacao",
                    basicProperties: null,
                    body: body
                );

                Console.WriteLine("Mensagem publicada com sucesso na fila 'estoque_atualizacao'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao publicar mensagem no RabbitMQ: {ex.Message}");
            }
        }
    }
}
