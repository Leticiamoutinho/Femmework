using Femmework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Femmework.API.Infra.Configurations
{
    public class ValidacaoBiometricaConfiguration : IEntityTypeConfiguration<ValidacaoBiometrica>
    {
        public void Configure(EntityTypeBuilder<ValidacaoBiometrica> builder)
        {
            builder.ToTable("validacao_biometrica");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.Foto)
                .HasColumnName("foto")
                .HasColumnType("longtext")
                .IsRequired();

            builder.Property(e => e.IdPessoa)
                .HasColumnName("id_pessoa")
                .IsRequired(false);

            builder.Property(e => e.Valid)
                .HasColumnName("valid")
                .IsRequired(false);

            builder.Property(e => e.CriadoEm)
                .HasColumnName("criado_em")
                .HasDefaultValueSql("NOW()");

            builder.HasOne(e => e.Pessoa)
                .WithMany(p => p.ValidacoesBiometricas)
                .HasForeignKey(e => e.IdPessoa)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
