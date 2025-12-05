using Microsoft.AspNetCore.Mvc;

namespace PROYECTO.Controllers
{
    public class PersonalController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
