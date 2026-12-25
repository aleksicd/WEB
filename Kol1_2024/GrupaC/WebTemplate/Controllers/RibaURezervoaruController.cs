namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class RibaURezervoaruController : ControllerBase
{
    public IspitContext Context { get; set; }

    public RibaURezervoaruController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("Azuriraj/{idRez}/{idRibe}")]
    public async Task<ActionResult> Azuriraj(int idRez, int idRibe, int broj, DateTime datum)
    {
        var rezervoar = await Context.Rezervoar.FindAsync(idRez);

        if(rezervoar == null)
            return NotFound();

        var riba = await Context.Riba.FindAsync(idRibe);

        if(riba == null)
            return NotFound();

        var podaci = await Context.RUR
        .FirstOrDefaultAsync(p => p.Rezervoar == rezervoar && p.Riba == riba);

        if(podaci == null)
            return NotFound();

        podaci.BrJedinki = broj;
        podaci.DatDodavanja = datum;

        await Context.SaveChangesAsync();

        return Ok(podaci);
    }

    [HttpGet("UkupnaMasa/{idR}")]
    public async Task<ActionResult> UkupnaMasa(int idR)
    {
        var rezervoar = await Context.Rezervoar.FindAsync(idR);

        if(rezervoar == null)
            return NotFound();

        var ukupno = await Context.RUR
        .Where(a => a.Rezervoar == rezervoar)
        .SumAsync(a => a.Riba!.Masa * a.BrJedinki);

        return Ok(ukupno);
    }
}
