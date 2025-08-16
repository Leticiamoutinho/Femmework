namespace Femmework.API.Domain.DTO
{
    public class ValidacaoBiometricaDto
    {
        public long Id { get; set; }
        public string Foto { get; set; } = null!;
        public long? IdPessoa { get; set; }
        public bool? Valid { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
