namespace PruebaLogin.DTOs;

public class LoginRequest
{
    public string Username { get; set; } = "";

    public string Password { get; set; } = "";
}


public class LoginResponse
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = "";
    public string? Usuario { get; set; }
    public int Intentos { get; set; }
    public string? Token { get; set; }
}