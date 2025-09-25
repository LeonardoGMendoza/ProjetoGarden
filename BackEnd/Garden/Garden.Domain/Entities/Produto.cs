using System;

namespace Garden.Domain.Entities
{
    public class Produto
    {
        public int IdProduto { get; private set; }
        public string NomeProduto { get; private set; }
        public string Descricao { get; private set; }
        public decimal Preco { get; private set; }
        public int EstoqueDisponivel { get; private set; }
        public string ImagemUrl { get; private set; }

        protected Produto() { }

        public Produto(string nomeProduto, string descricao, decimal preco, int estoqueDisponivel, string imagemUrl)
        {
            NomeProduto = nomeProduto ?? throw new ArgumentNullException(nameof(nomeProduto));
            Descricao = descricao ?? throw new ArgumentNullException(nameof(descricao));
            Preco = preco;
            EstoqueDisponivel = estoqueDisponivel;
            ImagemUrl = imagemUrl ?? throw new ArgumentNullException(nameof(imagemUrl));
        }

        public void AtualizarEstoque(int quantidade)
        {
            if (quantidade < 0) throw new ArgumentException("Quantidade não pode ser negativa");
            EstoqueDisponivel = quantidade;
        }

        public void AtualizarPreco(decimal novoPreco)
        {
            if (novoPreco < 0) throw new ArgumentException("Preço não pode ser negativo");
            Preco = novoPreco;
        }
    }
}
