using Microsoft.EntityFrameworkCore;
using PruebaLogin.Data;

namespace PruebaLogin.Services
{
    public class ParametroService
    {
        private readonly AppDbContext _context;

        public ParametroService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetInt(string codigo)
        {
            var parametro = await _context.ParametrosSistema
                .FirstOrDefaultAsync(x => x.Codigo == codigo);

            if (parametro == null)
                throw new Exception($"No existe el parámetro {codigo}");

            return int.Parse(parametro.Valor);
        }

        public async Task<string> GetString(string codigo)
        {
            var parametro = await _context.ParametrosSistema
                .FirstOrDefaultAsync(x => x.Codigo == codigo);

            if (parametro == null)
                throw new Exception($"No existe el parámetro {codigo}");

            return parametro.Valor;
        }

        public async Task<bool> GetBool(string codigo)
        {
            return (await GetString(codigo)) == "S";
        }
    }
}