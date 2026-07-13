namespace PruebaLogin.Models
{
    public class ParametroSistema
    {
        public string Codigo { get; set; } = null!;
        public string Valor { get; set; } = null!;
        public string TipoDato { get; set; } = null!;
        public string Encriptar { get; set; } = "N";
        public string Modificable { get; set; } = "S";
        public string? Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
