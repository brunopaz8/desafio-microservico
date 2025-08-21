
using EstoqueService.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutoService _service;

    public ProdutosController(ProdutoService service)
    {
        _service = service;
    }

    [HttpGet("{id}/disponibilidade")]
    public async Task<IActionResult> VerificarDisponibilidade(int id)
    {
        var disponibilidade = await _service.VerificarDisponibilidadeAsync(id);

        if (disponibilidade == null)
            return NotFound();

        return Ok(disponibilidade);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _service.ListarProdutosAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var produto = await _service.ObterProdutoPorIdAsync(id);
        return produto == null ? NotFound() : Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ProdutoDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var novoProduto = await _service.CriarProdutoAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = novoProduto.Id }, novoProduto);
    }

    [HttpPut("{id}/estoque")]
    public async Task<IActionResult> AtualizarEstoque(int id, [FromBody] int novaQuantidade)
    {
        await _service.AtualizarEstoqueAsync(id, novaQuantidade);
        return NoContent();
    }
}
