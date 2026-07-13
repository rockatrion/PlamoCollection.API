using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PruebaLogin.Data;
using PruebaLogin.Models;
using PruebaLogin.DTOs;

namespace PruebaLogin.Pages;

public class PruebaModel : PageModel
{
    private readonly AppDbContext _context;

    public List<Usuario> Usuarios { get; set; } = new();

    public PruebaModel(AppDbContext context)
    {
        _context = context;
    }

    public async Task OnGet()
    {
        Usuarios = await _context.Usuarios.ToListAsync();
    }
}