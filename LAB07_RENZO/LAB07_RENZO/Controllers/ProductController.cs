using LAB07_RENZO.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LAB07_RENZO.Controllers;
[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    [HttpPost]
    public IActionResult CreateProduct([FromBody] CreateProductDto product)
    {
        return Ok(new { message = "Producto creado exitosamente." });
    }
}
