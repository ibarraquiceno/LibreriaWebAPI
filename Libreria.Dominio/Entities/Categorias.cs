using System.ComponentModel.DataAnnotations;

namespace Libreria.Dominio.Entities
{
    public class Categorias
    {
        [Key]
        public int id_categoria { get; set; }
        public string nombre { get; set; } = null!;
        public string? descripcion { get; set; }

        public List<Libros> Libros { get; set; } = new();

    }
}
