namespace PROYECTO.Models
{
    public class AgendaModel{
        public int Id { get; set; }
        public string Fecha { get; set; }
        public string Hora { get; set; }
        public bool Estado { get; set; }
        public UsuarioModel FkUsuario { get; set; }
        public RecursoModel FkRecurso { get; set; }
        public ParametroAgendaModel FkParametro { get; set; }
    }
}
