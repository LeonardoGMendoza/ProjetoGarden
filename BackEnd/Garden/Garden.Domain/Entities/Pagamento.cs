using System;

namespace Garden.Domain.Entities
{
    public class Pagamento
    {
        public int IdPagamento { get; private set; }
        public int PedidoId { get; private set; }
        public string FormaPagamento { get; private set; }
        public string Status { get; private set; }
        public DateTime DataPagamento { get; private set; }

        // Navigation property
        public Pedido Pedido { get; private set; }

        protected Pagamento() { }

        public Pagamento(int pedidoId, string formaPagamento, string status)
        {
            PedidoId = pedidoId;
            FormaPagamento = formaPagamento ?? throw new ArgumentNullException(nameof(formaPagamento));
            Status = status ?? throw new ArgumentNullException(nameof(status));
            DataPagamento = DateTime.UtcNow;
        }

        public void AtualizarStatus(string novoStatus)
        {
            Status = novoStatus ?? throw new ArgumentNullException(nameof(novoStatus));
        }
    }
}
