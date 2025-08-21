using EstoqueService.Data;
using EstoqueService.Models;
using EstoqueService.Models.DTOs;
using Microsoft.EntityFrameworkCore;

public class ProdutoService
{
    private readonly EstoqueDbContext _context;

    public ProdutoService(EstoqueDbContext context)
    {
        _context = context;
    }
    
    public async Task<ProdutoDisponibilidadeDTO> VerificarDisponibilidadeAsync(int produtoId)
    {
        var produto = await _context.Produtos.FindAsync(produtoId);

        if (produto == null)
            return null;

        return new ProdutoDisponibilidadeDTO
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Quantidade = produto.QuantidadeEmEstoque
        };
    }
    public async Task<List<ProdutoResponseDTO>> ListarProdutosAsync()
    {
        return await _context.Produtos
            .Select(p => new ProdutoResponseDTO
            {
                Id = p.Id,
                Nome = p.Nome,
                Descricao = p.Descricao,
                Preco = p.Preco,
                QuantidadeEmEstoque = p.QuantidadeEmEstoque
            })
            .ToListAsync();
    }

    public async Task<ProdutoResponseDTO> ObterProdutoPorIdAsync(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return null;

        return new ProdutoResponseDTO
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            QuantidadeEmEstoque = produto.QuantidadeEmEstoque
        };
    }

    public async Task<ProdutoResponseDTO> CriarProdutoAsync(ProdutoDTO dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            QuantidadeEmEstoque = dto.QuantidadeEmEstoque
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return new ProdutoResponseDTO
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            QuantidadeEmEstoque = produto.QuantidadeEmEstoque
        };
    }

    public async Task AtualizarEstoqueAsync(int produtoId, int novaQuantidade)
    {
        var produto = await _context.Produtos.FindAsync(produtoId);
        if (produto != null)
        {
            produto.QuantidadeEmEstoque = novaQuantidade;
            await _context.SaveChangesAsync();
        }
    }

    public async Task ReduzirEstoqueAsync(int produtoId, int quantidadeVendida)
    {
        var produto = await _context.Produtos.FindAsync(produtoId);
        if (produto != null && produto.QuantidadeEmEstoque >= quantidadeVendida)
        {
            produto.QuantidadeEmEstoque -= quantidadeVendida;
            await _context.SaveChangesAsync();
        }
    }

}
