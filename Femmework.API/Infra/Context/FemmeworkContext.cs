using Femmework.API.Infra.Configurations;
using Femmework.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Femmework.Infra.Context
{
    public class FemmeworkContext : DbContext
    {
        public static string connectionString = "server=localhost;database=demo;port=3306;uid=root";

        public FemmeworkContext(DbContextOptions<FemmeworkContext> options) : base(options) { }

        public DbSet<Profissao> Profissoes { get; set; }
        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<ValidacaoBiometrica> ValidacoesBiometricas { get; set; }
        public DbSet<Servico> Servicos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //const string conexao
            //    = "server=localhost;database=demo;port=3306;uid=root";

            //const string conexao
            //    = "server=mysql.em3soft.com.br;database=em3soft41;port=3306;uid=em3soft41;password=Etec20252H3";

            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ProfissaoConfiguration());
            modelBuilder.ApplyConfiguration(new PessoaConfiguration());
            modelBuilder.ApplyConfiguration(new ValidacaoBiometricaConfiguration());
            modelBuilder.ApplyConfiguration(new ServicoConfiguration());
        }
    }
}