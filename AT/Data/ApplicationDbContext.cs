using AT.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AT.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Reserva> Reservas { get; set; } = null!;
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; } = null!;
        public DbSet<Destino> Destinos { get; set; } = null!;
        public DbSet<PacoteDestino> PacoteDestinos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<PacoteDestino>()
                .HasKey(pd => new { pd.PacoteTuristicoId, pd.DestinoId });

            builder.Entity<PacoteDestino>()
                .HasOne(pd => pd.PacoteTuristico)
                .WithMany(p => p.PacoteDestinos)
                .HasForeignKey(pd => pd.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<PacoteDestino>()
                .HasOne(pd => pd.Destino)
                .WithMany(d => d.PacoteDestinos)
                .HasForeignKey(pd => pd.DestinoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Destino>()
                .Property(d => d.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Entity<Destino>()
                .Property(d => d.Pais)
                .IsRequired()
                .HasMaxLength(100);

            builder.Entity<PacoteTuristico>()
                .Property(p => p.Titulo)
                .IsRequired()
                .HasMaxLength(200);

            builder.Entity<PacoteTuristico>()
                .Property(p => p.Preco)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Cliente>()
                .Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(150);

            builder.Entity<Cliente>()
                .Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.Entity<Reserva>()
                .HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reserva>()
                .HasOne(r => r.PacoteTuristico)
                .WithMany()
                .HasForeignKey(r => r.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reserva>()
                .Property(r => r.Total)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Reserva>()
                .Property(r => r.IsDeleted)
                .HasDefaultValue(false);

            builder.Entity<Reserva>()
                .Property(r => r.DeletedAt)
                .HasColumnType("datetime2");

            builder.Entity<Reserva>()
                .HasQueryFilter(r => !r.IsDeleted);


            builder.Entity<Cliente>().OwnsOne(c => c.Endereco, e =>
            {
                e.Property(p => p.Logradouro).HasMaxLength(200).IsRequired();
                e.Property(p => p.Cidade).HasMaxLength(100).IsRequired();
                e.Property(p => p.Estado).HasMaxLength(2).IsRequired();
                e.Property(p => p.Cep).HasMaxLength(20).IsRequired();
            });
        }
    }
}