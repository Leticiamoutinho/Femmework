namespace Femmework.API.Domain.DTO
{
    public class ValidacaoBiometricaUpdateRequest
    {
        public string Foto { get; set; } = null!;
        public bool? Valid { get; set; }
    }
}
