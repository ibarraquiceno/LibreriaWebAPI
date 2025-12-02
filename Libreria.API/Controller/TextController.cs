using Microsoft.AspNetCore.Mvc;

namespace Libreria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("La API funciona correctamente ??");
    }
}
