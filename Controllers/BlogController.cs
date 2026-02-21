using Microsoft.AspNetCore.Mvc;

namespace OdevMvc.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
