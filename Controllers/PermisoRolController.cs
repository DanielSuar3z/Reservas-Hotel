using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using PROYECTO.DATA;

namespace PROYECTO.Controllers
{
    [Authorize(Roles = "1")]
    public class PermisoRolController : Controller
    {
        Procesos procesos = new Procesos();
        public IActionResult PermisoRol(){
            ViewBag.rol = procesos.MostrarRol();
            ViewBag.user = procesos.ListarUsuario();
            return View();
        }

        [HttpPost]
        public ActionResult EditarRol(){
            procesos.EditarRol(Convert.ToInt32(Request.Form["input-invisible"]+""), Convert.ToInt32(Request.Form["Edit-Rol"]));
            return RedirectToAction("PermisoRol");
        }


    }
}
