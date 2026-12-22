namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class AerodromController : ControllerBase
{
    public IspitContext Context { get; set; }

    public AerodromController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajAerodrom")]
    public async Task<ActionResult> DodajAerodrom([FromBody] Aerodrom a)
    {
        try
        {
            await Context.Aerodromi.AddAsync(a);
            await Context.SaveChangesAsync();
            return StatusCode(201, $"Aerodrom {a.ID} kreiran");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
