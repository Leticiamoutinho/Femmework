namespace Femmework.API.Domain.DTO
{
    public class ServicoUpdateRequest
    {
        public string? Name { get; set; }
        public string Descricao { get; set; } = null!;
        public bool Ativo { get; set; }
    }
}
