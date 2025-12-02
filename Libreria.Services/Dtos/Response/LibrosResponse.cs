namespace Libreria.Services.Dtos.Request
{
    public class LibrosResponse
    {
        public int id_libro { get; set; }
        public string titulo { get; set; }
        public int id_autor { get; set; }
        public int id_categoria { get; set; }
        public int anio_publicacion { get; set; }

    }
}
