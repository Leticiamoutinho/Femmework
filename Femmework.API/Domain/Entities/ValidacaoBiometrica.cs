using System;

namespace Femmework.Domain.Entities
{
    public class ValidacaoBiometrica
    {
        public long Id { get; set; }
        public string? Foto { get; set; }
        public long? IdPessoa { get; set; }
        public bool? Valid { get; set; }
        public DateTime CriadoEm { get; set; }

        public Pessoa? Pessoa { get; set; }
    }
}