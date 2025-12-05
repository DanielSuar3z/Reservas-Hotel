using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.HttpSys;
using Org.BouncyCastle.Asn1.Cmp;
using PROYECTO.DATA;
using PROYECTO.Models;
using PROYECTO.SERVICIOS;
using System.Data;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace PROYECTO.Controllers{
    public class LoginController : Controller{
        Procesos procesos= new Procesos();
        public IActionResult Index(){
            
            return View();
        }

        public IActionResult Registro(){
            ViewBag.ltd = procesos.Listar("LISTARTIPODOC");
            ViewBag.lgp = procesos.Listar("LISTARGENERO");
            return View();
        }

        public IActionResult Recuperar(){
            return View();
        }

        public IActionResult Principal(){
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "App");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(String NOMBRECORREO, String PWORD){
            UsuarioModel usuario = procesos.ValidarUsuario(NOMBRECORREO, PWORD);
            if(usuario.Nombre != null){
                var claims = new List<Claim>{
                    new Claim (ClaimTypes.Name, usuario.Nombre),
                    new Claim (ClaimTypes.Role, usuario.Rol.Id+""),
                };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Login");
            }
                return RedirectToAction("Index", "App");
        }

        public async Task<IActionResult> Logout(){
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }

        [HttpPost]
        public ActionResult Registrar(){
            PersonaModel persona = new PersonaModel();
            persona.Id =Convert.ToInt32(Request.Form["numerodocumento"]);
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
            usuario.Persona= persona;

            procesos.RegistrarUsuario(usuario);

            return RedirectToAction("Index", "Login");
        }

        static string GenerateRandomSequence(){
            Random random = new Random();
            string sequence = string.Empty;
            for (int i = 0; i < 7; i++){
                int randomNumber = random.Next(1, 10); // Genera un número aleatorio entre 1 y 9.
                sequence += randomNumber.ToString();
            }
            return sequence;
        }

        [HttpPost]
        public ActionResult RecuperarPword(String correo){
            String contra = GenerateRandomSequence();
            Boolean aux =procesos.BUSCARCOREO(correo, contra);
            if (aux)
            {
                ServicioGmail enviar = new ServicioGmail();
                enviar.SendEmailGmail(correo, "Recuperación de contraseña", "Esta es su nueva contraseña: " + contra);
                return RedirectToAction("Index", "Login");
            }
            else{
                return View("Recuperar");
            }
            
        }
    }
}