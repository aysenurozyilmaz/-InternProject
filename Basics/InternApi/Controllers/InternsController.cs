using InternApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class InternsController : ControllerBase
{
    private readonly RepositoryContext _context;

    public InternsController(RepositoryContext context)
    {
        _context = context;
    }

    // Tüm kayıtları getir
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var interns = await _context.Listsdbs.ToListAsync();
        return Ok(interns);
    }

    // ID'ye göre tek kayıt getir
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var intern = await _context.Listsdbs.FindAsync(id);
        if (intern == null)
            return NotFound(new { message = "No interns found." });

        return Ok(intern);
    }

    // Yeni kayıt ekle
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Listsdb intern)
    {
        if (intern == null)
            return BadRequest(new { message = "The data sent is empty." });

        _context.Listsdbs.Add(intern);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = intern.Id }, intern);
    }

    // Güncelleme
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Listsdb intern)
    {
        if (id != intern.Id)
            return BadRequest(new { message = "ID does not match." });

        _context.Entry(intern).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Silme
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var intern = await _context.Listsdbs.FindAsync(id);
        if (intern == null)
            return NotFound(new { message = "No interns found." });

        _context.Listsdbs.Remove(intern);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
