using InternApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ApiController : ControllerBase
{
    private readonly RepositoryContext _context;

    public ApiController(RepositoryContext context)
    {
        _context = context;
    }

    // GET - Tüm kayıtları getir
    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            var data = _context.Listsdbs.ToList();
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message,
                stackTrace = ex.StackTrace
            });
        }
    }

    // Test endpoint
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { message = "API is working" });
    }

    // POST - Yeni kayıt ekle
    [HttpPost]
    public IActionResult Create([FromBody] Listsdb intern)
    {
        if (intern == null)
            return BadRequest(new { message = "The data sent is empty." });

        try
        {
            _context.Listsdbs.Add(intern);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetAll), new { id = intern.Id }, intern);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "An error occurred while adding the record.",
                error = ex.Message,
                details = ex.InnerException?.Message
            });
        }
    }
}
