using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EstoqueService.Messages
{
    public class PedidoMessage
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}