namespace Garden.Application.DTOs
{
    public class ClienteDto
    {
        public int IdCliente { get; set; }
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
    }
}