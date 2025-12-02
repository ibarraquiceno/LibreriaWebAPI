using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Libreria.Dominio.Entities
{
    public class Libros
    {
        [Key]
        public int id_libro { get; set; }
        public string titulo { get; set; } = null!;

        [ForeignKey("Autor")]
        public int id_autor { get; set; }

        [ForeignKey("Categoria")]
        public int id_categoria { get; set; }

        public int anio_publicacion { get; set; }

        public Autores Autor { get; set; } = null!;
        public Categorias Categoria { get; set; } = null!;
        public List<Prestamos> Prestamos { get; set; } = new();

    }
}
