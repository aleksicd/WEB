namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class MaterijalController : ControllerBase
{
    public IspitContext Context { get; set; }

    public MaterijalController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajMaterijal")]
    public async Task<ActionResult> DodajMaterijal([FromBody] Materijal m)
    {
        try
        {
            await Context.M.AddAsync(m);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Materijal {m.ID} dodat u bazu");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
