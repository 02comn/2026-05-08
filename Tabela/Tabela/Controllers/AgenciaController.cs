using Microsoft.AspNetCore.Mvc;

namespace Tabela.Controllers
{
    public class AgenciaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
