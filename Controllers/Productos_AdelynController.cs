using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class Productos_AdelynController : ControllerBase
{
    private readonly AppDbContext _context;

    public Productos_AdelynController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Productos_Adelyn
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Productos_Adelyn>>> GetProductos()
    {
        return await _context.Productos_Adelyn.ToListAsync();
    }

    // GET: api/Productos_Adelyn/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Productos_Adelyn>> GetProducto(int id)
    {
        var producto = await _context.Productos_Adelyn.FindAsync(id);

        if (producto == null)
        {
            return NotFound();
        }

        return producto;
    }

    // POST: api/Productos_Adelyn
    [HttpPost]
    public async Task<ActionResult<Productos_Adelyn>> PostProducto(Productos_Adelyn producto)
    {
        _context.Productos_Adelyn.Add(producto);
        await _context.SaveChangesAsync();

        return Ok(producto);
    }

    // PUT: api/Productos_Adelyn/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutProducto(int id, Productos_Adelyn producto)
    {
        if (id != producto.IdProducto)
        {
            return BadRequest();
        }

        _context.Entry(producto).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Productos_Adelyn/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProducto(int id)
    {
        var producto = await _context.Productos_Adelyn.FindAsync(id);

        if (producto == null)
        {
            return NotFound();
        }

        _context.Productos_Adelyn.Remove(producto);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
