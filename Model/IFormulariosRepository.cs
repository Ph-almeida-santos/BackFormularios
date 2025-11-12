namespace WebApi.Model
{
    public interface IFormulariosRepository
    {
        void Add(FormularioCliente formulario);
        List<FormularioCliente> Get();
    }
}
