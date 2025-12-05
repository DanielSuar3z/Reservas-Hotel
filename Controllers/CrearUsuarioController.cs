using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PROYECTO.DATA;
using PROYECTO.Models;

namespace PROYECTO.Controllers
{
    [Authorize(Roles = "1, 3")]
    public class CrearUsuarioController : Controller
    {
        Procesos procesos = new Procesos();

        public IActionResult VerUsuarios()
        {
            ViewBag.mostraruser = procesos.ListarUsuario();
            return View();
        }

        public IActionResult CrearUsuario()
        {
            ViewBag.ltd2 = procesos.Listar("LISTARTIPODOC");
            ViewBag.lgp2 = procesos.Listar("LISTARGENERO");
            return View();
        }

        [HttpPost]
        public ActionResult Registrar()
        {
            PersonaModel persona = new PersonaModel();
            persona.Id = Convert.ToInt32(Request.Form["numerodocumento"]);
            persona.Nombre1 = Request.Form["primernombre"];
            persona.Nombre2 = Request.Form["segundonombre"];
            persona.Apellido1 = Request.Form["primerapellido"];
            persona.Apellido2 = Request.Form["segundoapellido"];
            persona.Fechanacimiento = Request.Form["fechanacimiento"];
            persona.Telefono = Request.Form["telefono"];
            persona.Fktipodoc = Request.Form["tipodocumento"];
            persona.Fkgenero = Request.Form["genero"];

            UsuarioModel usuario = new UsuarioModel();
            usuario.Correo = Request.Form["correo"];
            usuario.Contrasenia = Request.Form["contrasena"];
            usuario.Persona = persona;

            procesos.RegistrarUsuario(usuario);

            return RedirectToAction("CrearUsuario", "CrearUsuario");
        }
    }
}