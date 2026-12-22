namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class PnPController : ControllerBase
{
    public IspitContext Context { get; set; }

    public PnPController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajPotrosacaNaPodrucju")]
    public async Task<ActionResult> DodajPotrosacaNaPodrucju([FromBody] PotrosacNaPodrucju PnP)
    {
        try
        {
            await Context.PnP.AddAsync(PnP);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Podaci o potrosacu na podrucju {PnP.ID} kreirani");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("PronadjiPotrosace/{IDPodrucja}")]
    public async Task<ActionResult> PronadjiPotrosace(DateTime dat1, DateTime dat2, int IDPodrucja)
    {
        var podrucje = await Context.DP.FindAsync(IDPodrucja);

        if(podrucje == null)
            return NotFound("Podrucje ne postoji");

        var potrosaci = await Context.PnP
        .Where(p => p.PotpisanUgovor >= dat1 && p.PotpisanUgovor <= dat2 && p.Dp == podrucje)
        .ToListAsync();

        return Ok(potrosaci);
    }
}
