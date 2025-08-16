using System;

namespace Femmework.Domain.Entities
{
    public class Pessoa
    {
        public long Id { get; set; }
        public required string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public required string Email { get; set; }
        public required string Senha { get; set; }
        public required string Telefone { get; set; }
        public required string Logradouro { get; set; }
        public string? Numero { get; set; }
        public string? Cep { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public long? IdProfissao { get; set; }
        public string? Cpf { get; set; }
        public DateTime CriadoEm { get; set; }

        public Profissao? Profissao { get; set; }
        public List<ValidacaoBiometrica>? ValidacoesBiometricas { get; set; }
        public List<Servico>? Servicos { get; set; }
    }
}