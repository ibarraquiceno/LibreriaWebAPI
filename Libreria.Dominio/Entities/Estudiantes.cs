using System.ComponentModel.DataAnnotations;

namespace Libreria.Dominio.Entities
{
    public class Estudiantes
    {
        [Key]
        public int id_estudiante { get; set; }
        public string nombre { get; set; } = null!;
        public string grado { get; set; } = null!;
        public string email { get; set; } = null!;

        public List<Prestamos> Prestamos { get; set; } = new();
    }
}
