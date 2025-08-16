namespace Femmework.API.Domain.DTO
{
    public class PessoaDto
    {
        public long Id { get; set; }
        public string Nome { get; set; } = null!;
        public DateTime DataNascimento { get; set; }
        public string Email { get; set; } = null!;
        public string Telefone { get; set; } = null!;
        public string Logradouro { get; set; } = null!;
        public string? Numero { get; set; }
        public string? Cep { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public long? IdProfissao { get; set; }
        public string? Cpf { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
