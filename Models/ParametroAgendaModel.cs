namespace PROYECTO.Models
{
    public class ParametroAgendaModel{
        public int Id { get; set; }
        public string Fecha1 { get; set; } 
        public string Fecha2 { get; set; }
        public TimeSpan HoraIn { get; set; }
        public TimeSpan HoraOut { get; set; }
        public int Lapso { get; set; }
        public bool Lunes { get; set; }
        public bool Martes { get; set; }
        public bool Miercoles { get; set; }
        public bool Jueves { get; set; }
        public bool Viernes { get; set; }
        public bool Sabado { get; set; }
        public bool Domingo { get; set; }
        public UsuarioModel FkUsuario { get; set; }
    }
}
