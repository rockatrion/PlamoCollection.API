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
                entity.ToTable("seg_usuario");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("usr_id")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Username)
                    .HasColumnName("usr_username")
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(e => e.Nombre)
                    .HasColumnName("usr_nombre")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.PasswordHash)
                    .HasColumnName("usr_password")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.Estado)
                    .HasColumnName("usr_estado")
                    .HasMaxLength(1)
                    .HasDefaultValue("A")
                    .IsRequired();

                entity.Property(e => e.Intentos)
                    .HasColumnName("usr_estado")
                    .HasDefaultValue((short)0)
                    .IsRequired();

                entity.Property(e => e.FechaCreacion)
                    .HasColumnName("usr_fec_creacion")
                    .IsRequired();

                entity.Property(e => e.UsuarioCreacion)
                    .HasColumnName("usr_usu_creacion")
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(e => e.FechaModificacion)
                    .HasColumnName("usr_fec_modificacion");

                entity.Property(e => e.UsuarioModificacion)
                    .HasColumnName("usr_usu_modificacion")
                    .HasMaxLength(30);

                entity.Property(e => e.Intentos)
                   .HasColumnName("usr_intentos")
                   .HasDefaultValue((short)0)
                   .IsRequired();

                entity.Property(e => e.FechaUltimoLogin)
                    .HasColumnName("usr_fec_ultimo_login");

                entity.HasIndex(e => e.Username)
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