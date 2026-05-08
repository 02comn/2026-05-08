using Microsoft.AspNetCore.Mvc;

namespace Tabela.Controllers
{
    public class CarteiraController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
