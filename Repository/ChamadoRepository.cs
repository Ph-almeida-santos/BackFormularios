using WebEmMVC.Context;

namespace WebApi.Repository
{
    public class ChamadoRepository
    {
        private readonly AppDbContext _context;
        public ChamadoRepository(AppDbContext context)
        {
            _context = context;
        }
        public string GerarProtocolo()
        {
            var numeros = _context.Formularios
                .Where(f => f.NumeroProtocolo.StartsWith("REQ"))
                .Select(f => f.NumeroProtocolo.Replace("REQ", ""))
                .ToList()
                .Select(n => int.TryParse(n, out int num) ? num : 0)
                .DefaultIfEmpty(0);

            int ultimoNumero = numeros.Max() + 1;
            string protocolo = $"REQ{ultimoNumero}";

            while (_context.Formularios.Any(f => f.NumeroProtocolo == protocolo))
            {
                ultimoNumero++;
                protocolo = $"REQ{ultimoNumero}";
            }

            return protocolo;
        }
    }
}
