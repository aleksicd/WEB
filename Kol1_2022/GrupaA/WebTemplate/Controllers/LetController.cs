namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class LetController : ControllerBase
{
    public IspitContext Context { get; set; }

    public LetController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajLet/{polazni}/{dolazni}/{letelicaId}")]
    public async Task<ActionResult> DodajLet([FromBody] Let l, int polazni, int dolazni, int letelicaId)
    {
        try
        {
            var polazniAerodrom = await Context.Aerodromi.FindAsync(polazni);
            var dolazniAerodrom = await Context.Aerodromi.FindAsync(dolazni);
            var letelica = await Context.Letelice.FindAsync(letelicaId);

            if(polazniAerodrom == null)
                return NotFound();
            if(dolazniAerodrom == null)
                return NotFound();
            if(letelica == null)
                return NotFound();

            if(l.BrojPutnika > letelica.KapacitetPutnika)
                return BadRequest("Prevelik broj putnika");
            l.PolazniAerodrom = polazniAerodrom;
            l.DolazniAerodrom = dolazniAerodrom;
            l.Letelica = letelica;

            await Context.Letovi.AddAsync(l);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Let {l.ID} kreiran");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("PreuzmiLet/{aerodromId}")]
    public async Task<ActionResult> PreuzmiLet(int aerodromId)
    {
        try
        {
            var aerodrom = await Context.Aerodromi.FindAsync(aerodromId);

            if(aerodrom == null)
                return NotFound();

            var podaci = await Context.Letovi
            .Include(p => p.PolazniAerodrom)
            .Include(p => p.DolazniAerodrom)
            .Include(p => p.Letelica)
            .Where(p => p.PolazniAerodrom!.ID == aerodromId)
            .ToListAsync();

            /* Eventualno ovako ali posto se traze svi podaci onda moze preko include
            var podaci = await Context.Letovi
            .Where(p => p.PolazniAerodrom!.ID == aerodromId)
            .Select(p => new
            {
                Let = new
                {
                    p.ID,
                    p.VremePoletanja,
                    p.VremeSletanja,
                    p.BrojPutnika
                },
                PolazniAerodrom = new
                {
                    p.PolazniAerodrom!.ID,
                    p.PolazniAerodrom.Naziv,
                    p.PolazniAerodrom.Kod,
                    p.PolazniAerodrom.Lokacija,
                    p.PolazniAerodrom.KapacitetLetelica,
                    p.PolazniAerodrom.KapacitetPutnika
                },
                DolazniAerodrom = new
                {
                    p.DolazniAerodrom!.ID,
                    p.DolazniAerodrom.Naziv,
                    p.DolazniAerodrom.Kod,
                    p.DolazniAerodrom.Lokacija,
                    p.DolazniAerodrom.KapacitetLetelica,
                    p.DolazniAerodrom.KapacitetPutnika
                },
                Letelica = new
                {
                    p.Letelica!.ID,
                    p.Letelica.Naziv,
                    p.Letelica.KapacitetPutnika,
                    p.Letelica.BrojOsoblja,
                    p.Letelica.BrojMotora
                }
            })
            .ToListAsync();
            */

            return Ok(podaci);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("ProsecnaDuzinaLeta/{polazniId}/{dolazniId}")]
    public async Task<ActionResult> ProsecnaDuzinaLeta(int polazniId, int dolazniId)
    {
        try
        {
            var polazni = await Context.Letovi.FindAsync(polazniId);
            var dolazni = await Context.Letovi.FindAsync(dolazniId);

            if(polazni == null)
                return NotFound();

            if(dolazni == null)
                return NotFound();

            var letovi = await Context.Letovi
            .Where(l => l.PolazniAerodrom!.ID == polazniId && l.DolazniAerodrom!.ID == dolazniId)
            .ToListAsync();

            if(letovi.Count == 0)
                return NotFound();

            var prosek = letovi.Average(l => (l.VremeSletanja - l.VremePoletanja).TotalMinutes);

            return Ok(prosek);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
