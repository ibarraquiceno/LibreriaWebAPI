using Libreria.Dominio.Entities;
using Libreria.Infrastructure.Data;
using Libreria.Services.Dtos.Request;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Libreria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudiantesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EstudiantesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.Estudiantes.ToListAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);
        if (estudiante == null) return NotFound();
        return Ok(estudiante);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EstudiantesRequest request)
    {
        var estudiante = new Estudiantes
        {
            nombre = request.nombre,
            grado = request.grado,
            email = request.email
        };

        _context.Estudiantes.Add(estudiante);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = estudiante.id_estudiante }, estudiante);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] EstudiantesRequest request)
    {
        if (id != request.id_estudiante)
            return BadRequest("El ID del estudiante no coincide.");

        var estudiante = await _context.Estudiantes.FindAsync(id);
        if (estudiante == null) return NotFound();

        estudiante.nombre = request.nombre;
        estudiante.grado = request.grado;
        estudiante.email = request.email;

        await _context.SaveChangesAsync();
        return NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var estudiante = await _context.Estudiantes.FindAsync(id);
        if (estudiante == null) return NotFound();

        _context.Estudiantes.Remove(estudiante);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
