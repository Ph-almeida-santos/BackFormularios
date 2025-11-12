using WebApi.Model;
using WebEmMVC.Context;

namespace WebApi.Data
{
    public class FormulariosRepository : IFormulariosRepository
    {
        private readonly AppDbContext _context = new AppDbContext();
        public void Add(FormularioCliente formulario)
        {
            _context.Formularios.Add(formulario);
            _context.SaveChanges();
        }

        public List<FormularioCliente> Get()
        {
            return _context.Formularios.ToList();
        }
    }
}
