using System;

namespace Garden.Domain.Entities
{
    public class Cliente
    {
        public int IdCliente { get; private set; }   // PK
        public string NomeCompleto { get; private set; }
        public string Email { get; private set; }
        public string SenhaHash { get; private set; }
        public string Telefone { get; private set; }
        public DateTime DataCadastro { get; private set; }
        public DateTime? UltimoLogin { get; set; }

        // Construtor padrão para EF
        protected Cliente() { }

        // Construtor principal
        public Cliente(string nomeCompleto, string email, string senha, string telefone)
        {
            if (string.IsNullOrWhiteSpace(nomeCompleto))
                throw new ArgumentNullException(nameof(nomeCompleto));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException(nameof(email));

            if (string.IsNullOrWhiteSpace(senha))
                throw new ArgumentNullException(nameof(senha));

            if (string.IsNullOrWhiteSpace(telefone))
                throw new ArgumentNullException(nameof(telefone));

            NomeCompleto = nomeCompleto;
            Email = email;
            Telefone = telefone;

            SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha);
            DataCadastro = DateTime.UtcNow;
        }

        //Métodos de domínio
        public bool VerificarSenha(string senha)
        {
            if (string.IsNullOrEmpty(SenhaHash))
                throw new InvalidOperationException("Senha não definida");

            return BCrypt.Net.BCrypt.Verify(senha, SenhaHash);
        }

        public void AlterarSenha(string novaSenha)
        {
            if (string.IsNullOrWhiteSpace(novaSenha))
                throw new ArgumentNullException(nameof(novaSenha));

            SenhaHash = BCrypt.Net.BCrypt.HashPassword(novaSenha);
        }

        public void AtualizarEmail(string novoEmail)
        {
            if (string.IsNullOrWhiteSpace(novoEmail))
                throw new ArgumentNullException(nameof(novoEmail));

            Email = novoEmail;
        }

        public void AtualizarTelefone(string novoTelefone)
        {
            if (string.IsNullOrWhiteSpace(novoTelefone))
                throw new ArgumentNullException(nameof(novoTelefone));

            Telefone = novoTelefone;
        }
    }
}

