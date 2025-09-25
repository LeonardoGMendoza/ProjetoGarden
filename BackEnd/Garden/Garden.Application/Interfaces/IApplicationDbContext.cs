using Garden.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Garden.Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Cliente> Clientes { get; set; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}