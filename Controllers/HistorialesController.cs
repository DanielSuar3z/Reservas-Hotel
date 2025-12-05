using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PROYECTO.Controllers
{
    public class HistorialesController : Controller
    {
        public IActionResult Historiales()
        {
            return View();
        }
    }
}
