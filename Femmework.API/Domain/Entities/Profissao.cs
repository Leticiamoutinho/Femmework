using System;

namespace Femmework.Domain.Entities
{
    public class Profissao
    {
        public long Id { get; set; }
        public required string Nome { get; set; }
        public string? Descricao { get; set; }
        public DateTime CriadoEm { get; set; }

        public List<Pessoa>? Pessoas { get; set; }
    }
}