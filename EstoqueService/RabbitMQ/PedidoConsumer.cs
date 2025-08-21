using System.Text;
using System.Text.Json;
using EstoqueService.Messages;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EstoqueService.RabbitMQ
{
    public class PedidoConsumer : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _config;
        private IConnection _connection;
        private IModel _channel;

        public PedidoConsumer(IServiceScopeFactory scopeFactory, IConfiguration config)
        {
            _scopeFactory = scopeFactory;
            _config = config;
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            var factory = new ConnectionFactory()
            {
                HostName = _config["RabbitMQ:Host"],
                UserName = _config["RabbitMQ:User"],
                Password = _config["RabbitMQ:Password"]
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(
                queue: "estoque_atualizacao",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            return base.StartAsync(cancellationToken);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumer = new EventingBasicConsumer(_channel);

            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                try
                {
                    var pedido = JsonSerializer.Deserialize<PedidoMessage>(message);

                    if (pedido == null || pedido.ProdutoId <= 0 || pedido.Quantidade <= 0)
                    {
                        Console.WriteLine("Mensagem inválida recebida.");
                        _channel.BasicAck(ea.DeliveryTag, false);
                        return;
                    }

                    using var scope = _scopeFactory.CreateScope();
                    var produtoService = scope.ServiceProvider.GetRequiredService<ProdutoService>();
                    await produtoService.ReduzirEstoqueAsync(pedido.ProdutoId, pedido.Quantidade);

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao processar mensagem: {ex.Message}");
                }
            };

            _channel.BasicConsume(
                queue: "estoque_atualizacao",
                autoAck: false,
                consumer: consumer
            );

            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            _channel?.Close();
            _connection?.Close();
            base.Dispose();
        }
    }
}
