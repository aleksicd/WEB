namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class KorisnikController : ControllerBase
{
    public IspitContext Context { get; set; }

    public KorisnikController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajKorisnika")]
    public async Task<ActionResult> DodajKorisnika([FromBody] Korisnik k)
    {
        try
        {
            await Context.K.AddAsync(k);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Korisnik {k.ID} kreiran");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
