using Microsoft.AspNetCore.Mvc;

namespace OdevMvc.Controllers
{
    public class HakkimdaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
