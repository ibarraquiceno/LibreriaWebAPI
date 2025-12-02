using Libreria.Dominio.Entities;
using Libreria.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Libreria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrestamosController : ControllerBase
{
    private readonly AppDbContext _context;

    public PrestamosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.Prestamos
            .Include(p => p.Estudiante)
            .Include(p => p.Libro)
            .ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var prestamo = await _context.Prestamos
            .Include(p => p.Estudiante)
            .Include(p => p.Libro)
            .FirstOrDefaultAsync(p => p.id_prestamo == id);

        if (prestamo == null) return NotFound();

        return Ok(prestamo);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Prestamos prestamo)
    {
        _context.Prestamos.Add(prestamo);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = prestamo.id_prestamo }, prestamo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Prestamos prestamo)
    {
        if (id != prestamo.id_prestamo) return BadRequest();

        _context.Entry(prestamo).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var prestamo = await _context.Prestamos.FindAsync(id);
        if (prestamo == null) return NotFound();

        _context.Prestamos.Remove(prestamo);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}