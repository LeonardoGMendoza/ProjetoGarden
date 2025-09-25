using MediatR;

namespace Garden.Application.Commands
{
    public class CreateClienteCommand : IRequest<int>
    {
        public string NomeCompleto { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public string Telefone { get; set; }
    }
}