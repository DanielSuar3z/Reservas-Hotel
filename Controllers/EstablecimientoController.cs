using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PROYECTO.DATA;
using PROYECTO.Models;

namespace PROYECTO.Controllers
{
    [Authorize (Roles = "1")]
    public class EstablecimientoController : Controller
    {
        Procesos procesos = new Procesos();

        public IActionResult EditarEstablecimiento()
        {
            ViewBag.tipoest = procesos.Listar("LISTARTIPOEST");
            EstablecimientoModel establecimiento = procesos.MostrarEstablecimiento();
            if (establecimiento.Nombre != null)
            {
                ViewBag.a = establecimiento;
            }
            return View();
        }

        [HttpPost]
        public ActionResult Registrar(){
            EstablecimientoModel Establecimiento = new EstablecimientoModel();
            Establecimiento.Nombre = Request.Form["nombre"];
            Establecimiento.TipoEst = new TipoEstModel(){
                Nombre = Request.Form["tipo-establecimiento"]
            };
            Establecimiento.Correo = Request.Form["correo"];
            Establecimiento.Telefono = Request.Form["telefono"];
            Establecimiento.Direccion = Request.Form["direccion"];
            Establecimiento.Descripcion = Request.Form["descripcion"];

            procesos.RegistrarEstablecimiento(Establecimiento, "CREARESTABLECIMIENTO");
            return RedirectToAction("EditarEstablecimiento", "Establecimiento");
        }

        [HttpPost]
        public ActionResult Modificar(){
            EstablecimientoModel Establecimiento = new EstablecimientoModel();
            Establecimiento.Nombre = Request.Form["nombre"];
            Establecimiento.TipoEst = new TipoEstModel()
            {
                Nombre = Request.Form["tipo-establecimiento"]
            };
            Establecimiento.Correo = Request.Form["correo"];
            Establecimiento.Telefono = Request.Form["telefono"];
            Establecimiento.Direccion = Request.Form["direccion"];
            Establecimiento.Descripcion = Request.Form["descripcion"];

            procesos.RegistrarEstablecimiento(Establecimiento, "EDITARESTABLECIMIENTO");
            return RedirectToAction("EditarEstablecimiento", "Establecimiento");
        }
    }
}
