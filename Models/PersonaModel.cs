namespace PROYECTO.Models
{
    public class PersonaModel
    {
        public int Id { get; set; }
        public string Nombre1 { get; set; }
        public string? Nombre2 { get; set; }
        public string Apellido1 { get; set; }   
        public string? Apellido2 { get;set; }
        public string? Fechanacimiento { get; set; }
        public string? Telefono { get; set; }
        public string? Fktipodoc { get; set; }
        public string? Fkgenero { get; set; }
    }
}
