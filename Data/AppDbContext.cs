using Microsoft.EntityFrameworkCore;
using PruebaLogin.Models;

namespace PruebaLogin.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<ParametroSistema> ParametrosSistema { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuario");

                entity.HasKey(e => e.IdUsuario);

                entity.Property(e => e.IdUsuario)
                    .HasColumnName("id_usuario")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Username)
                    .HasColumnName("username")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.PasswordHash)
                    .HasColumnName("password_hash")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(100);

                entity.Property(e => e.Nombre)
                    .HasColumnName("nombre")
                    .HasMaxLength(100);

                entity.Property(e => e.Estado)
                    .HasColumnName("estado")
                    .HasMaxLength(1)
                    .HasDefaultValue("A")
                    .IsRequired();

                entity.Property(e => e.FechaCreacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .IsRequired();

                entity.Property(e => e.FechaUltimoLogin)
                    .HasColumnName("fecha_ultimo_login");

                entity.Property(e => e.IntentosFallidos)
                    .HasColumnName("intentos_fallidos")
                    .HasDefaultValue(0);

                entity.Property(e => e.Bloqueado)
                    .HasColumnName("bloqueado")
                    .HasMaxLength(1)
                    .HasDefaultValue("N")
                    .IsRequired();

                entity.HasIndex(e => e.Username)
                    .IsUnique();

                entity.HasIndex(e => e.Email)
                    .IsUnique();
            });

            modelBuilder.Entity<ParametroSistema>(entity =>
            {
                entity.ToTable("parametro_sistema");

                entity.HasKey(e => e.Codigo);

                entity.Property(e => e.Codigo).HasColumnName("codigo");
                entity.Property(e => e.Valor).HasColumnName("valor");
                entity.Property(e => e.TipoDato).HasColumnName("tipo_dato");
                entity.Property(e => e.Encriptar).HasColumnName("encriptar");
                entity.Property(e => e.Modificable).HasColumnName("modificable");
                entity.Property(e => e.Descripcion).HasColumnName("descripcion");
                entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion");
                entity.Property(e => e.FechaModificacion).HasColumnName("fecha_modificacion");
            });
        }
    }
}