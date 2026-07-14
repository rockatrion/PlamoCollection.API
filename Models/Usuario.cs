using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaLogin.Models
{
    [Table("seg_usuario")]
    public class Usuario
    {
        [Key]
        [Column("usr_id")]
        public long Id { get; set; }

        [Required]
        [MaxLength(30)]
        [Column("usr_username")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("usr_nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Column("usr_password")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(1)]
        [Column("usr_estado")]
        public string Estado { get; set; } = "A";

        [Column("usr_intentos")]
        public short Intentos { get; set; } = 0;

        [Required]
        [Column("usr_fec_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(30)]
        [Column("usr_usu_creacion")]
        public string UsuarioCreacion { get; set; } = "SYSTEM";

        [Column("usr_fec_modificacion")]
        public DateTime? FechaModificacion { get; set; }

        [MaxLength(30)]
        [Column("usr_usu_modificacion")]
        public string? UsuarioModificacion { get; set; }

        [Column("usr_fec_ultimo_login")]
        public DateTime? FechaUltimoLogin { get; set; }
    }
}