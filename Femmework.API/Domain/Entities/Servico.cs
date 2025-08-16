using System;

namespace Femmework.Domain.Entities
{
    public class Servico
    {
        public long Id { get; set; }
        public long IdPessoa { get; set; }
        public string? Name { get; set; }
        public required string Descricao { get; set; } = String.Empty;
        public bool Ativo { get; set; }
        public DateTime CriadoEm { get; set; }

        public Pessoa? Pessoa { get; set; }
    }
}