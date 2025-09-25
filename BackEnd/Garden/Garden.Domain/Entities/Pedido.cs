using System;
using System.Collections.Generic;

namespace Garden.Domain.Entities
{
    public class Pedido
    {
        public int IdPedido { get; private set; }
        public int ClienteId { get; private set; }
        public DateTime DataPedido { get; private set; }
        public decimal ValorTotal { get; private set; }
        public string Status { get; private set; }

        // Navigation properties
        public Cliente Cliente { get; private set; }
        public ICollection<ItemDoPedido> Itens { get; private set; }
        public Pagamento Pagamento { get; private set; }

        protected Pedido() { }

        public Pedido(int clienteId, decimal valorTotal, string status)
        {
            ClienteId = clienteId;
            ValorTotal = valorTotal;
            Status = status ?? throw new ArgumentNullException(nameof(status));
            DataPedido = DateTime.UtcNow;
        }

        public void AtualizarStatus(string novoStatus)
        {
            Status = novoStatus ?? throw new ArgumentNullException(nameof(novoStatus));
        }

        public void AtualizarValorTotal(decimal novoValor)
        {
            if (novoValor < 0) throw new ArgumentException("Valor não pode ser negativo");
            ValorTotal = novoValor;
        }
    }
}
