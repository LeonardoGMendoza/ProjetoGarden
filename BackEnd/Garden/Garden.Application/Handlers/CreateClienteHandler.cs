using Garden.Application.Commands;
using Garden.Application.Interfaces;
using Garden.Domain.Entities;
using MediatR;
using Garden.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Garden.Application.Handlers
{
    public class CreateClienteHandler : IRequestHandler<CreateClienteCommand, int>
    {
        private readonly IApplicationDbContext _context;

        public CreateClienteHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateClienteCommand request, CancellationToken cancellationToken)
        {
            var cliente = new Cliente(
                request.NomeCompleto,
                request.Email,
                request.Senha,
                request.Telefone
                
            );

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync(cancellationToken);
            return cliente.IdCliente;
        }
    }
}