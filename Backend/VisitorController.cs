using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class VisitorController : ControllerBase
{
    private readonly VisitorContext _context;

    public VisitorController(VisitorContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> SaveVisitor([FromBody] Visitor visitor)
    {
        visitor.Timestamp = DateTime.UtcNow;
        _context.Visitors.Add(visitor);
        await _context.SaveChangesAsync();

        Console.WriteLine($"Incheckning: {visitor.Name} kl {visitor.Timestamp}");
        return Ok("Saved!");
    }

    [HttpGet]
    public async Task<IActionResult> GetVisitors()
    {
        var visitors = await _context.Visitors.ToListAsync();
        return Ok(visitors);
    }
}
