using Microsoft.AspNetCore.Mvc;
using WebApi.Model;
using WebApi.Repository;
using WebApi.ViewModel;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/formularios")]
    public class FormulariosController : ControllerBase
    {
        private ChamadoRepository _chamadoRepository { get; set; }
        private readonly IFormulariosRepository _formulariosRepository;

        public FormulariosController(IFormulariosRepository formulariosRepository)
        {
            _formulariosRepository = formulariosRepository ?? throw new ArgumentNullException(nameof(formulariosRepository));
        }

        [HttpPost]
        public IActionResult Add(FormulariosViewModel formularioView)
        {
            var formulario = new FormularioCliente(formularioView.Nome!,
                formularioView.Empresa!,
                formularioView.Email!,
                formularioView.Telefone!,
                formularioView.Categoria!,
                formularioView.Descricao!
            );
            formulario.DataCriacao = DateTime.Now;
            formulario.NumeroProtocolo = _chamadoRepository.GerarProtocolo();
            _formulariosRepository.Add(formulario);

            return Ok();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var formularios = _formulariosRepository.Get();
            return Ok(formularios);
        }
    }
}
