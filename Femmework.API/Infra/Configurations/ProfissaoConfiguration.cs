using Femmework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Femmework.API.Infra.Configurations
{
    public class ProfissaoConfiguration : IEntityTypeConfiguration<Profissao>
    {
        public void Configure(EntityTypeBuilder<Profissao> builder)
        {
            builder.ToTable("profissao");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.Nome)
                .HasColumnName("nome")
                .HasMaxLength(200)
                .IsRequired(false);

            builder.Property(e => e.Descricao)
                .HasColumnName("descricao")
                .HasColumnType("text")
                .IsRequired(false);

            builder.Property(e => e.CriadoEm)
                .HasColumnName("criado_em")
                .HasDefaultValueSql("NOW()");
        }
    }
}
