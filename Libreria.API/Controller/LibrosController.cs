using Libreria.Dominio.Entities;
using Libreria.Infrastructure.Data;
using Libreria.Services.Dtos.Request;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrosController : ControllerBase
{
    private readonly AppDbContext _context;

    public LibrosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Libros
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.Libros
            .Include(l => l.Autor)
            .Include(l => l.Categoria)
            .ToListAsync());
    }

    // GET: api/Libros/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var libro = await _context.Libros
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.id_libro == id);

        if (libro == null) return NotFound();

        var response = new LibrosResponse
        {
            id_libro = libro.id_libro,
            titulo = libro.titulo,
            id_autor = libro.id_autor,
            id_categoria = libro.id_categoria,
            anio_publicacion = libro.anio_publicacion
        };

        return Ok(response);
    }

    // POST: api/Libros
    [HttpPost]
    public async Task<IActionResult> Create(LibrosRequest request)
    {
        var libro = new Libros
        {
            titulo = request.titulo,
            id_autor = request.id_autor,
            id_categoria = request.id_categoria,
            anio_publicacion = request.anio_publicacion
        };

        _context.Libros.Add(libro);
        await _context.SaveChangesAsync();

        var response = new LibrosResponse
        {
            id_libro = libro.id_libro,
            titulo = libro.titulo,
            id_autor = libro.id_autor,
            id_categoria = libro.id_categoria,
            anio_publicacion = libro.anio_publicacion
        };

        return CreatedAtAction(nameof(GetById), new { id = libro.id_libro }, response);
    }


    // PUT: api/Libros/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] LibrosRequest request)
    {
        if (id != request.id_libro)
            return BadRequest("El ID del libro no coincide.");

        var libro = await _context.Libros.FindAsync(id);
        if (libro == null) return NotFound();

        libro.titulo = request.titulo;
        libro.id_autor = request.id_autor;
        libro.id_categoria = request.id_categoria;
        libro.anio_publicacion = request.anio_publicacion;

        await _context.SaveChangesAsync();
        return NoContent();
    }


    // DELETE: api/Libros/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var libro = await _context.Libros.FindAsync(id);
        if (libro == null) return NotFound();

        // Validar que no tenga préstamos asociados
        bool tienePrestamos = await _context.Prestamos.AnyAsync(p => p.id_libro == id);
        if (tienePrestamos)
            return BadRequest("No se puede borrar el libro, tiene préstamos asociados.");

        _context.Libros.Remove(libro);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}