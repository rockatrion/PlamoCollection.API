namespace PruebaLogin.Models;

using System.ComponentModel.DataAnnotations;

public class Usuario
{
    public long IdUsuario { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? Email { get; set; }

    public string? Nombre { get; set; }

    public string Estado { get; set; } = "A";

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaUltimoLogin { get; set; }

    public int IntentosFallidos { get; set; }

    public string Bloqueado { get; set; } = "N";
}