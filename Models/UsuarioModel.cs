namespace PROYECTO.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Contrasenia { get; set; }
        public Boolean Estado { get; set; }
        public RolModel Rol { get; set; }
        public PersonaModel Persona { get; set; }
        public ServicioModel Servicio { get; set; }
    }
}
