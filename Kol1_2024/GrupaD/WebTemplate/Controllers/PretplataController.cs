using Castle.Components.DictionaryAdapter.Xml;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class PretplataController : ControllerBase
{
    public IspitContext Context { get; set; }

    public PretplataController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("PretplatiSe/{kId}/{aId}")]
    public async Task<ActionResult> PretplatiSe([FromBody] Pretplata p, int kId, int aId)
    {
        var korisnik = await Context.K.FindAsync(kId);

        if(korisnik == null)
            return NotFound();

        var aplikacija = await Context.A.FindAsync(aId);

        if(aplikacija == null)
            return NotFound();

        var pretplata = new Pretplata
        {
            KljucPretplate = p.KljucPretplate,
            DatumPretplate = DateTime.Now,
            BrojMeseci = p.BrojMeseci,
            K = korisnik,
            A = aplikacija
        };

        await Context.P.AddAsync(pretplata);
        await Context.SaveChangesAsync();

        return StatusCode(201, $"Kreirana pretplata {pretplata.ID}");
    }

    [HttpPut("ProduziPretplatu/{pId}/{brMeseci}")]
    public async Task<ActionResult> ProduziPretplatu(int pId, int brMeseci)
    {
        var pretplata = await Context.P.FindAsync(pId);

        if(pretplata == null)
            return NotFound();

        pretplata.BrojMeseci = brMeseci;
        pretplata.DatumPretplate = DateTime.Now;

        await Context.SaveChangesAsync();

        return Ok($"Pretplata {pretplata.ID} obnovljena");
    }

    [HttpGet("PronadjiKorisnike")]
    public async Task<ActionResult> PronadjiKorisnike()
    {
        var brojIsteklih = await Context.P
        .Where(p => p.DatumPretplate.AddMonths(p.BrojMeseci) < DateTime.Now)
        .Select(p => p.K!.ID)
        .Distinct()
        .CountAsync();

        return Ok($"Broj korisnika sa isteklom pretplatom: {brojIsteklih}");
    }

    [HttpGet("UkupnaZarada")]
    public async Task<ActionResult> UkupnaZarada()
    {
        var ukupno = await Context.P.SumAsync(p => p.A!.MesecnaPretplata * p.BrojMeseci);

        return Ok($"Ukupna zarada za sve korisnike {ukupno}");
    }
}
