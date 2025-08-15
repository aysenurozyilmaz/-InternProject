using Microsoft.AspNetCore.Mvc;


namespace InternApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}