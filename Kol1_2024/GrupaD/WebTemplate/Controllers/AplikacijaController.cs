namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class AplikacijaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public AplikacijaController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajAplikaciju")]
    public async Task<ActionResult> DodajAplikaciju([FromBody] Aplikacija a)
    {
        try
        {
            await Context.A.AddAsync(a);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Aplikacija {a.ID} kreirana");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
