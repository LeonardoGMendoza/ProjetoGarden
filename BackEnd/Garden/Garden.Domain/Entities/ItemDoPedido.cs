namespace Garden.Domain.Entities
{
    public class ItemDoPedido
    {
        public int IdItemDoPedido { get; private set; }
        public int ProdutoId { get; private set; }
        public int PedidoId { get; private set; }
        public int Quantidade { get; private set; }

        // Navigation properties
        public Produto Produto { get; private set; }
        public Pedido Pedido { get; private set; }

        protected ItemDoPedido() { }

        public ItemDoPedido(int produtoId, int pedidoId, int quantidade)
        {
            ProdutoId = produtoId;
            PedidoId = pedidoId;
            Quantidade = quantidade;
        }

        public void AtualizarQuantidade(int novaQuantidade)
        {
            if (novaQuantidade < 0) throw new ArgumentException("Quantidade não pode ser negativa");
            Quantidade = novaQuantidade;
        }
    }
}