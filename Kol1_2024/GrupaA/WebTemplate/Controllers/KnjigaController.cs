namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class KnjigaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public KnjigaController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajKnjigu")]
    public async Task<ActionResult> DodajKnjigu([FromBody] Knjiga k)
    {
        try
        {
            await Context.K.AddAsync(k);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Knjiga {k.ID} kreirana");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
