using Libreria.Dominio.Entities;
using Libreria.Infrastructure.Data;
using Libreria.Services.Dtos.Request;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.Categorias.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null) return NotFound();
        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoriasRequest request)
    {
        var categoria = new Categorias
        {
            nombre = request.nombre,
            descripcion = request.descripcion
        };

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = categoria.id_categoria }, categoria);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CategoriasRequest request)
    {
        if (id != request.id_categoria)
            return BadRequest("El ID de la categoría no coincide.");

        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
            return NotFound("La categoría no existe.");

        categoria.nombre = request.nombre;
        categoria.descripcion = request.descripcion;

        await _context.SaveChangesAsync();
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null) return NotFound();

        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
