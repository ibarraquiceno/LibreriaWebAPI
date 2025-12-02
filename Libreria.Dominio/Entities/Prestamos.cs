using System.ComponentModel.DataAnnotations;

namespace Libreria.Dominio.Entities
{
    public class Prestamos
    {
        [Key]
        public int id_prestamo { get; set; }

        public int id_estudiante { get; set; }
        public int id_libro { get; set; }

        public DateTime fecha_prestamo { get; set; }
        public DateTime? fecha_devolucion { get; set; }
        public string estado { get; set; } = null!;

        public Estudiantes Estudiante { get; set; } = null!;
        public Libros Libro { get; set; } = null!;


    }
}
