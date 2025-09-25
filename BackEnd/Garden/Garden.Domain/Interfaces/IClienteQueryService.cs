using Garden.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Garden.Domain.Interfaces
{
    public interface IClienteQueryService
    {
        Task<IEnumerable<ClienteDto>> GetClientesCompactAsync();
        Task<ClienteDto?> GetByIdAsync(int id);
    }
}