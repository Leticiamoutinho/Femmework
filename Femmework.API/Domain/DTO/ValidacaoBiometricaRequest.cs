namespace Femmework.API.Domain.DTO
{
    public class ValidacaoBiometricaRequest
    {
        public string Foto { get; set; } = null!;
        public long? IdPessoa { get; set; }
        public bool? Valid { get; set; }
    }
}
