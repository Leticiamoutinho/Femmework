using Femmework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Femmework.API.Infra.Configurations
{
    public class ServicoConfiguration : IEntityTypeConfiguration<Servico>
    {
        public void Configure(EntityTypeBuilder<Servico> builder)
        {
            builder.ToTable("servicos");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.IdPessoa)
                .HasColumnName("id_pessoa")
                .IsRequired();

            builder.Property(e => e.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(e => e.Descricao)
                .HasColumnName("descricao")
                .HasColumnType("text")
                .IsRequired();

            builder.Property(e => e.Ativo)
                .HasColumnName("ativo")
                .HasDefaultValue(true)
                .IsRequired();

            builder.Property(e => e.CriadoEm)
                .HasColumnName("criado_em")
                .HasDefaultValueSql("NOW()");

            builder.HasOne(e => e.Pessoa)
                .WithMany(p => p.Servicos)
                .HasForeignKey(e => e.IdPessoa)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
