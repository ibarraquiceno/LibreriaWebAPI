using System.ComponentModel.DataAnnotations;

namespace Libreria.Dominio.Entities
{
    public class Autores
    {
        [Key]
        public int id_autor { get; set; }
        public string nombre { get; set; } = null!;
        public string? nacionalidad { get; set; }

        public List<Libros> Libros { get; set; } = new();

    }
}
