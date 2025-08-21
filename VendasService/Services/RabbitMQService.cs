using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using VendasService.Models.DTOs;

public class RabbitMQService
{
    private readonly IConfiguration _config;

    public RabbitMQService(IConfiguration config)
    {
        _config = config;
    }

    public void PublicarPedido(Pedido pedido)
    {
        try
        {
            var factory = new ConnectionFactory()
            {
                HostName = _config["RabbitMQ:Host"],
                UserName = _config["RabbitMQ:User"],
                Password = _config["RabbitMQ:Password"]
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: "estoque_atualizacao",
                                 durable: true,
                                 exclusive: false,
                                 autoDelete: false,
                                 arguments: null);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(pedido));

            var properties = channel.CreateBasicProperties();
            properties.Persistent = true;

            channel.BasicPublish(exchange: "",
                                 routingKey: "estoque_atualizacao",
                                 basicProperties: properties,
                                 body: body);

            Console.WriteLine("Pedido publicado com sucesso.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao publicar no RabbitMQ: {ex.Message}");
        }
    }
}
