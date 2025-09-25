using Garden.Application.Interfaces;

using Garden.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Garden.Domain.Entities;
using System.Threading.Tasks;

namespace Garden.Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly IApplicationDbContext _context;

        public ClienteRepository(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Cliente cliente)
        {
            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync(default);
        }

        public async Task<Cliente> GetByIdAsync(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Clientes.AnyAsync(c => c.Email == email);
        }
    }
}