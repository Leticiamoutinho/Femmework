namespace Femmework.API.Domain.DTO
{
    public class ProfissaoDto
    {
        public long Id { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
