using Microsoft.AspNetCore.Mvc;

namespace OdevMvc.Controllers
{
    public class ProjelerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
