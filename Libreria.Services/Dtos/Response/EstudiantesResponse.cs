namespace Libreria.Services.Dtos.Request
{
    public class EstudiantesResponse
    {
        public int id_estudiante { get; set; }
        public string? nombre { get; set; }
        public string? grado { get; set; }
        public string? email { get; set; }
    }
}
