namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class RezervoarController : ControllerBase
{
    public IspitContext Context { get; set; }

    public RezervoarController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajRezervoar")]
    public async Task<ActionResult> DodajRezervoar([FromBody] Rezervoar r)
    {
        try
        {
            await Context.Rezervoar.AddAsync(r);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Kreiran rezervoar {r.ID}");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("PronadjiRezervoare")]
    public async Task<ActionResult> PronadjiRezervoare()
    {
        var rezervoari = await Context.Rezervoar
        .Where(r => r.DatCiscenja.AddDays(r.FrekvencijaCiscenja) <= DateTime.Today)
        .ToListAsync();

        return Ok(rezervoari);
    }
}
