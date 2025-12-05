using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PROYECTO.DATA;
using PROYECTO.Models;

namespace PROYECTO.Controllers
{
    [Authorize(Roles = "1")]
    public class ServicioRecursoController : Controller{
        Procesos procesos = new Procesos();
        public IActionResult ServicioRecurso(){
            ViewBag.Recursos = procesos.ListarRecurso();
            ViewBag.Servicios = procesos.ListarServicio();
            return View();
        }

        public IActionResult AsignarUsuarioServicio(){
            ViewBag.servicios = procesos.Listar("LISTARNOMBRESERVICIO");
            ViewBag.usuarios = procesos.Listar("LISTARNOMBRETRABAJADOR");
            ViewBag.encargados = procesos.EncargadosServicio();
            return View();
        }

        [HttpPost]
        public ActionResult AgregarRecurso(){
            procesos.CrearRecurso(Convert.ToInt32(Request.Form["recurso"]));
            return RedirectToAction("ServicioRecurso", "ServicioRecurso");
        }

        [HttpPost]
        public ActionResult AgregarServicio(){
            ServicioModel servicio = new ServicioModel();

            servicio.Nombre = Request.Form["servicio"];
            servicio.Valor = Convert.ToDouble(Request.Form["valor"]);

            procesos.CrearServicio(servicio);
            return RedirectToAction("ServicioRecurso", "ServicioRecurso");
        }

        [HttpPost]
        public ActionResult DoAsignarUsuarioServicio(){
            procesos.AsignarsuarioServicio(Request.Form["select-servicio"] + "", Request.Form["select-trabajador"] + "");
            return RedirectToAction("AsignarUsuarioServicio", "ServicioRecurso");
        }

    }
}
