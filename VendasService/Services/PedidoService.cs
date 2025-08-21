using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using VendasService.Data;
using VendasService.Models.DTOs;

public class PedidoService
{
    private readonly VendasDbContext _context;
    private readonly RabbitMQService _rabbit;
    private readonly HttpClient _httpClient;
    public PedidoService(VendasDbContext context, RabbitMQService rabbit, HttpClient httpClient)
    {
        _context = context;
        _rabbit = rabbit;
        _httpClient = httpClient;
    }

    public async Task<PedidoResponseDTO> CriarPedidoAsync(PedidoDTO dto)
    {
        if (dto.Quantidade <= 0)
            throw new ArgumentException("A quantidade deve ser maior que zero.");

        var response = await _httpClient.GetAsync($"http://localhost:5001/api/produtos/{dto.ProdutoId}/disponibilidade");

        if (!response.IsSuccessStatusCode)
            throw new ArgumentException("Produto não encontrado no estoque.");

        var json = await response.Content.ReadAsStringAsync();
        var produto = JsonSerializer.Deserialize<ProdutoDisponibilidadeDTO>(json);

        if (produto.Quantidade == 0 ||produto.Quantidade < dto.Quantidade)
            throw new InvalidOperationException($"Estoque insuficiente.");

        var pedido = new Pedido
        {
            ProdutoId = dto.ProdutoId,
            Quantidade = dto.Quantidade
        };

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        try
        {
            _rabbit.PublicarPedido(pedido);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao publicar pedido no RabbitMQ: {ex.Message}");
        }

        return new PedidoResponseDTO
        {
            Id = pedido.Id,
            ProdutoId = pedido.ProdutoId,
            Quantidade = pedido.Quantidade,
            DataPedido = pedido.DataPedido,
            Status = pedido.Status
        };
        
    }

    public async Task<List<PedidoResponseDTO>> ListarPedidosAsync()
    {
        return await _context.Pedidos
            .Select(p => new PedidoResponseDTO
            {
                Id = p.Id,
                ProdutoId = p.ProdutoId,
                Quantidade = p.Quantidade,
                DataPedido = p.DataPedido,
                Status = p.Status
            })
            .ToListAsync();
    }
}
