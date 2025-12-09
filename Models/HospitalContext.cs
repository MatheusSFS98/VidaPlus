using Microsoft.EntityFrameworkCore;

namespace VidaPlus.Models
{
    public class HospitalContext : DbContext
    {
        public HospitalContext(DbContextOptions<HospitalContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<ProfissionalSaude> ProfissionaisSaude { get; set; }
        public DbSet<UnidadeSaude> UnidadesSaude { get; set; }
        public DbSet<Consulta> Consultas { get; set; }
        public DbSet<Teleconsulta> Teleconsultas { get; set; }
        public DbSet<Prontuario> Prontuarios { get; set; }
        public DbSet<RegistroProntuario> RegistrosProntuario { get; set; }
        public DbSet<Prescricao> Prescricoes { get; set; }
        public DbSet<ItemPrescricao> ItensPrescricao { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Paciente)
                .WithOne(p => p.Usuario)
                .HasForeignKey<Paciente>(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.ProfissionalSaude)
                .WithOne(p => p.Usuario)
                .HasForeignKey<ProfissionalSaude>(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Paciente>()
                .HasOne(p => p.Prontuario)
                .WithOne(pr => pr.Paciente)
                .HasForeignKey<Prontuario>(pr => pr.PacienteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Paciente>()
                .HasMany(p => p.Consultas)
                .WithOne(c => c.Paciente)
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProfissionalSaude>()
                .HasMany(p => p.Consultas)
                .WithOne(c => c.Profissional)
                .HasForeignKey(c => c.ProfissionalId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProfissionalSaude>()
                .HasMany(p => p.Prescricoes)
                .WithOne(pr => pr.Profissional)
                .HasForeignKey(pr => pr.ProfissionalId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProfissionalSaude>()
                .HasMany(p => p.Registros)
                .WithOne(rp => rp.Profissional)
                .HasForeignKey(rp => rp.ProfissionalId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Consulta>()
                .HasOne(c => c.Teleconsulta)
                .WithOne(t => t.Consulta)
                .HasForeignKey<Teleconsulta>(t => t.ConsultaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Consulta>()
                .HasOne(c => c.Prescricao)
                .WithOne(p => p.Consulta)
                .HasForeignKey<Prescricao>(p => p.ConsultaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Consulta>()
                .HasMany(c => c.RegistrosProntuario)
                .WithOne(rp => rp.Consulta)
                .HasForeignKey(rp => rp.ConsultaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<UnidadeSaude>()
                .HasMany(u => u.Consultas)
                .WithOne(c => c.UnidadeSaude)
                .HasForeignKey(c => c.UnidadeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Prontuario>()
                .HasMany(pr => pr.Registros)
                .WithOne(rp => rp.Prontuario)
                .HasForeignKey(rp => rp.ProntuarioId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Prescricao>()
                .HasMany(p => p.Itens)
                .WithOne(ip => ip.Prescricao)
                .HasForeignKey(ip => ip.PrescricaoId)
                .OnDelete(DeleteBehavior.NoAction);

            // Nomes das tabelas
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Paciente>().ToTable("Pacientes");
            modelBuilder.Entity<ProfissionalSaude>().ToTable("ProfissionaisSaude");
            modelBuilder.Entity<UnidadeSaude>().ToTable("UnidadesSaude");
            modelBuilder.Entity<Consulta>().ToTable("Consultas");
            modelBuilder.Entity<Teleconsulta>().ToTable("Teleconsultas");
            modelBuilder.Entity<Prontuario>().ToTable("Prontuarios");
            modelBuilder.Entity<RegistroProntuario>().ToTable("RegistrosProntuario");
            modelBuilder.Entity<Prescricao>().ToTable("Prescricoes");
            modelBuilder.Entity<ItemPrescricao>().ToTable("ItensPrescricao");
        }

    }
}
