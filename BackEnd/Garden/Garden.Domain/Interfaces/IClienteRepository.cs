using Garden.Domain.Entities;
using System.Threading.Tasks;

namespace Garden.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task AddAsync(Cliente cliente);
        Task<Cliente> GetByIdAsync(int id);
        Task<bool> ExistsByEmailAsync(string email);
    }
}