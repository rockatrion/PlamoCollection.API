namespace PruebaLogin.DTOs
{
    public class UsuarioUpdateDto
    {
        public string Nombre { get; set; } = string.Empty;

        public string Estado { get; set; } = "A";

        public string? Password { get; set; }

        public string UsuarioModificacion { get; set; } = "SYSTEM";
    }
}