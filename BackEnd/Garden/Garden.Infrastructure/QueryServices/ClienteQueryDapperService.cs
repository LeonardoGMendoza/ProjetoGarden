using Dapper;
using Garden.Application.DTOs;
using Garden.Domain.Interfaces;
using System.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Garden.Infrastructure.Services
{
    public class ClienteQueryDapperService : IClienteQueryService
    {
        private readonly IDbConnection _connection;

        public ClienteQueryDapperService(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<ClienteDto>> GetClientesCompactAsync()
        {
            var sql = "SELECT IdCliente, NomeCompleto, Email, Telefone, DataCadastro FROM Clientes";
            return await _connection.QueryAsync<ClienteDto>(sql);
        }

        public async Task<ClienteDto?> GetByIdAsync(int id)
        {
            var sql = "SELECT IdCliente, NomeCompleto, Email, Telefone, DataCadastro FROM Clientes WHERE IdCliente = @Id";
            return await _connection.QueryFirstOrDefaultAsync<ClienteDto>(sql, new { Id = id });
        }
    }
}