using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace EstoqueService.Models.DTOs
{
    public class ProdutoDTO
{
    [Required]
    public string Nome { get; set; } 
    public string Descricao { get; set; } 
    public decimal Preco { get; set; }
    public int QuantidadeEmEstoque { get; set; }
}

}