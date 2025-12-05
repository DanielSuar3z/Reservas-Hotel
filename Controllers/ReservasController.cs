using Microsoft.AspNetCore.Mvc;
using PROYECTO.DATA;

namespace PROYECTO.Controllers
{
    public class ReservasController : Controller{

        Procesos procesos = new Procesos();
        public IActionResult CrearReserva()
        {
            ViewBag.servicios = procesos.MostrarServicios();

            return View();
        }

        public ActionResult MostrarEncargados(string nombre){

            return Json(procesos.MostrarEncargadosServicio(nombre));
        }

        public ActionResult MostrarFechasDisponibles(int id){
            return Json(procesos.MostrarFechasDisponibles(id));
        }

    }
}
