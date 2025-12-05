using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PROYECTO.DATA;
using PROYECTO.Models;

namespace PROYECTO.Controllers
{
    [Authorize(Roles = "1, 3")]
    public class VerAgendaController : Controller
    {
        Procesos procesos = new Procesos();
        public IActionResult VerAgenda(){
            ViewBag.trabajador = procesos.ListarTrabajador();
            return View();
        }

        [HttpPost]
        public ActionResult MostrarAgenda(string cedula){

           List<AgendaModel> a = procesos.MostrarAgenda(Convert.ToInt32(cedula));
             


            return Json(a);
        }
    }
}