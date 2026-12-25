using System.Reflection.Metadata;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class IsporucenMaterijalController : ControllerBase
{
    public IspitContext Context { get; set; }

    public IsporucenMaterijalController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpGet("UkupnoMaterijala/{idS}")]
    public async Task<ActionResult> UkupnoMaterijala(int idS)
    {
        var stovariste = await Context.S.FindAsync(idS);

        if(stovariste == null)
            return NotFound();

        var suma = await Context.IM.Where(s => s.S == stovariste).SumAsync(s => s.Kolicina);

        return Ok(suma);
    }

    [HttpDelete("ProdajMaterijal/{idS}/{idM}/{kol}")]
    public async Task<ActionResult> ProdajMaterijal(int idS, int idM, int kol)
    {
        var stovariste = await Context.S.FindAsync(idS);

        if(stovariste == null)
            return NotFound();

        var materijal = await Context.M.FindAsync(idM);

        if(materijal == null)
            return NotFound();

        var k = await Context.IM
        .Where(im => im.S == stovariste && im.M == materijal)
        .OrderBy(im => im.DatIsporuke)
        .FirstOrDefaultAsync();

        if(k == null)
            return NotFound();

        k!.Kolicina -= kol;

        await Context.SaveChangesAsync();

        return Ok(k);
    }

    [HttpGet("PronadjiMaterijal/{nazivS}")]
    public async Task<ActionResult> PronadjiMaterijal(string nazivS)
    {
        var stovariste = await Context.S.FirstOrDefaultAsync(s => s.Naziv == nazivS);

        if (stovariste == null)
            return NotFound();

        var materijal = await Context.IM
        .Where(im => im.S == stovariste)
        .GroupBy(im => im.M)
        .Select(m => new
        {
            Materijal = m.Key,
            Ukupno = m.Sum(im => im.Kolicina)
        })
        .OrderByDescending(im => im.Ukupno)
        .FirstOrDefaultAsync();

        return Ok(materijal);
    }
}
