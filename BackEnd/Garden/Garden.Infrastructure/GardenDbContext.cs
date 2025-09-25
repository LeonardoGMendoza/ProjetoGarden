using Garden.Application.Interfaces;
using Garden.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Garden.Infrastructure
{
    public class GardenDbContext : DbContext, IApplicationDbContext
    {
        public GardenDbContext(DbContextOptions<GardenDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<ItemDoPedido> ItensDoPedido { get; set; }
        public DbSet<Pagamento> Pagamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da entidade Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(c => c.IdCliente);
                entity.Property(c => c.NomeCompleto).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
                entity.Property(c => c.SenhaHash).IsRequired();
                entity.Property(c => c.Telefone).IsRequired().HasMaxLength(20);
                entity.Property(c => c.DataCadastro).IsRequired();
                entity.Property(c => c.UltimoLogin).IsRequired(false);
                entity.HasIndex(c => c.Email).IsUnique();
            });

            // Configuração da entidade Produto
            modelBuilder.Entity<Produto>(entity =>
            {
                entity.HasKey(p => p.IdProduto);
                entity.Property(p => p.NomeProduto).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Descricao).IsRequired();
                entity.Property(p => p.Preco).HasColumnType("decimal(10,4)").IsRequired();
                entity.Property(p => p.EstoqueDisponivel).IsRequired();
                entity.Property(p => p.ImagemUrl).IsRequired();
            });

            // Configuração da entidade Pedido
            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(p => p.IdPedido);
                entity.Property(p => p.ClienteId).IsRequired();
                entity.Property(p => p.DataPedido).IsRequired();
                entity.Property(p => p.ValorTotal).HasColumnType("decimal(10,4)").IsRequired();
                entity.Property(p => p.Status).IsRequired().HasMaxLength(50);

                // Relacionamentos
                entity.HasOne(p => p.Cliente)
                    .WithMany()
                    .HasForeignKey(p => p.ClienteId);
            });

            // Configuração da entidade ItemDoPedido
            modelBuilder.Entity<ItemDoPedido>(entity =>
            {
                entity.HasKey(i => i.IdItemDoPedido);
                entity.Property(i => i.ProdutoId).IsRequired();
                entity.Property(i => i.PedidoId).IsRequired();
                entity.Property(i => i.Quantidade).IsRequired();

                // Relacionamentos
                entity.HasOne(i => i.Produto)
                    .WithMany()
                    .HasForeignKey(i => i.ProdutoId);

                entity.HasOne(i => i.Pedido)
                    .WithMany(p => p.Itens)
                    .HasForeignKey(i => i.PedidoId);
            });

            // Configuração da entidade Pagamento
            modelBuilder.Entity<Pagamento>(entity =>
            {
                entity.HasKey(p => p.IdPagamento);
                entity.Property(p => p.PedidoId).IsRequired();
                entity.Property(p => p.FormaPagamento).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Status).IsRequired().HasMaxLength(50);
                entity.Property(p => p.DataPagamento).IsRequired();

                // Relacionamento
                entity.HasOne(p => p.Pedido)
                    .WithOne(p => p.Pagamento)
                    .HasForeignKey<Pagamento>(p => p.PedidoId);
            });
        }
    }
}