using Microsoft.AspNetCore.Mvc;

namespace Tabela.Controllers
{
    public class FuncionarioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
