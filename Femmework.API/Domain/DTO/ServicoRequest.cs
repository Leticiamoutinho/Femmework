namespace Femmework.API.Domain.DTO
{
    public class ServicoRequest
    {
        public long IdPessoa { get; set; }
        public string? Name { get; set; }
        public string Descricao { get; set; } = null!;
        public bool Ativo { get; set; } = true;
    }
}
