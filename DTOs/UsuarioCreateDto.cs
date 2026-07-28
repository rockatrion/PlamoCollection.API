namespace PruebaLogin.DTOs
{
    public class UsuarioCreateDto
    {
        public string Username { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string UsuarioCreacion { get; set; } = "SYSTEM";
    }
}