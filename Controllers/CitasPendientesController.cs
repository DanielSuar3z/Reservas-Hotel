using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PROYECTO.Controllers
{
    [Authorize(Roles = "1, 3")]
    public class CitasPendientesController : Controller
    {
        public IActionResult CitasPendientes()
        {
            return View();
        }
    }
}
