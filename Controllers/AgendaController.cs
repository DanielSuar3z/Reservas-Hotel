using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PROYECTO.DATA;
using PROYECTO.Models;

namespace PROYECTO.Controllers
{
    [Authorize(Roles = "1, 3")]
    public class AgendaController : Controller
    {
        Procesos procesos = new Procesos();

        public IActionResult Agenda(){
            ViewBag.trabajador = procesos.ListarTrabajador();
            return View();
        }

        [HttpPost]
        public ActionResult AgregarAgenda()
        {
            ParametroAgendaModel parametros = new ParametroAgendaModel();

            parametros.Fecha1 = Request.Form["fecha-inicio"];
            parametros.Fecha2 = Request.Form["fecha-final"];

            // Obtén los valores de horain y minutoin del formulario
            string horainStr = Request.Form["horain"];
            string minutoinStr = Request.Form["minutoin"];

            // Convierte los valores a enteros usando int.TryParse y asigna 0 si no se proporciona un valor válido
            int horain, minutoin;
            int.TryParse(horainStr, out horain);
            int.TryParse(minutoinStr, out minutoin);

            // Usa los valores para construir el TimeSpan
            parametros.HoraIn = TimeSpan.FromHours(horain) + TimeSpan.FromMinutes(minutoin);

            // Obtén los valores de horaout y minutoout del formulario
            string horaoutStr = Request.Form["horaout"];
            string minutooutStr = Request.Form["minutoout"];

            // Convierte los valores a enteros usando int.TryParse y asigna 0 si no se proporciona un valor válido
            int horaout, minutoout;
            int.TryParse(horaoutStr, out horaout);
            int.TryParse(minutooutStr, out minutoout);

            // Usa los valores para construir el TimeSpan
            parametros.HoraOut = TimeSpan.FromHours(horaout) + TimeSpan.FromMinutes(minutoout);

            parametros.Lapso = Convert.ToInt32(Request.Form["lapso-servicio"]);
            parametros.Lunes = Request.Form["Lunes"] == "on";
            parametros.Martes = Request.Form["Martes"] == "on";
            parametros.Miercoles = Request.Form["Miercoles"] == "on";
            parametros.Jueves = Request.Form["Jueves"] == "on";
            parametros.Viernes = Request.Form["Viernes"] == "on";
            parametros.Sabado = Request.Form["Sabado"] == "on";
            parametros.Domingo = Request.Form["Domingo"] == "on";

            parametros.FkUsuario = new UsuarioModel()
            {
                Id = Convert.ToInt32(Request.Form["fk-usuario"])
        };

            procesos.CrearParametroAgenda(parametros);
            return RedirectToAction("Agenda", "Agenda");
        }

    }
}
