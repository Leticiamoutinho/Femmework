namespace Femmework.API.Domain.DTO
{
    public class ServicoDto
    {
        public long Id { get; set; }
        public long IdPessoa { get; set; }
        public string? Name { get; set; }
        public string Descricao { get; set; } = null!;
        public bool Ativo { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
