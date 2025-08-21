using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VendasService.Models.DTOs;

namespace VendasService.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly PedidoService _service;

        public PedidosController(PedidoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CriarPedido([FromBody] PedidoDTO dto)
        {
            var pedido = await _service.CriarPedidoAsync(dto);
            return CreatedAtAction(nameof(ConsultarPedido), new { id = pedido.Id }, pedido);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ConsultarPedido(int id)
        {
            var pedidos = await _service.ListarPedidosAsync();
            var pedido = pedidos.FirstOrDefault(p => p.Id == id);
            return pedido == null ? NotFound() : Ok(pedido);
        }

        [HttpGet]
        public async Task<IActionResult> ListarPedidos()
            => Ok(await _service.ListarPedidosAsync());
    }

}