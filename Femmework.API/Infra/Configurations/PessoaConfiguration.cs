using Femmework.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Femmework.API.Infra.Configurations
{
    public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
    {
        public void Configure(EntityTypeBuilder<Pessoa> builder)
        {
            builder.ToTable("pessoa");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.Nome)
                .HasColumnName("nome")
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(e => e.DataNascimento)
                .HasColumnName("data_nascimento")
                .IsRequired();

            builder.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(e => e.Email)
                .IsUnique();

            builder.Property(e => e.Senha)
                .HasColumnName("senha")
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(e => e.Telefone)
                .HasColumnName("telefone")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(e => e.Logradouro)
                .HasColumnName("logradouro")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.Numero)
                .HasColumnName("numero")
                .HasMaxLength(10)
                .IsRequired(false);

            builder.Property(e => e.Cep)
                .HasColumnName("cep")
                .HasMaxLength(8)
                .IsRequired(false);

            builder.Property(e => e.Bairro)
                .HasColumnName("bairro")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(e => e.Cidade)
                .HasColumnName("cidade")
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(e => e.Estado)
                .HasColumnName("estado")
                .HasMaxLength(2)
                .IsRequired(false);

            builder.Property(e => e.IdProfissao)
                .HasColumnName("id_profissao")
                .IsRequired(false);

            builder.Property(e => e.Cpf)
                .HasColumnName("cpf")
                .HasMaxLength(11)
                .IsRequired(false);

            builder.HasIndex(e => e.Cpf)
                .IsUnique();

            builder.Property(e => e.CriadoEm)
                .HasColumnName("criado_em")
                .HasDefaultValueSql("NOW()");

            builder.HasOne(e => e.Profissao)
                .WithMany(p => p.Pessoas)
                .HasForeignKey(e => e.IdProfissao)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
