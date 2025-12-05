using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PROYECTO.Controllers
{
    [Authorize(Roles = "1")]
    public class GestionarTrabajadorController : Controller
    {
        public IActionResult GestionarTrabajador()
        {
            return View();
        }
    }
}
