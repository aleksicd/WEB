namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class ZaposlenjeController : ControllerBase
{
    public IspitContext Context { get; set; }

    public ZaposlenjeController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajLekaraBolnici/{lekarId}/{bolnicaId}/{IdBroj}/{Specijalnost}/{ugovor}")]
    public async Task<ActionResult> DodajLekara(int lekarId, int bolnicaId, int IdBroj, string Specijalnost, DateTime ugovor)
    {
        try
        {
            var lekar = await Context.Lekar.FindAsync(lekarId);

            if(lekar == null)
                return NotFound($"Lekar sa id {lekarId} ne postoji");

            var bolnica = await Context.Bolnica.FindAsync(bolnicaId);

            if(bolnica == null)
                return NotFound($"Bolnica sa id {bolnicaId} ne postoji");

            Zaposlenje z = new Zaposlenje
            {
              IDbroj = IdBroj,
              Bolnica = bolnica,
              Lekar = lekar,
              DatPotpisivanjaUgovora = ugovor,
              Specijalnost = Specijalnost
            };

            await Context.Zaposlenje.AddAsync(z);
            await Context.SaveChangesAsync(); 

            return StatusCode(201, $"Lekar {lekarId} zaposlen u bolnici {bolnicaId}");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("Informacije/{bolnicaId}")]
    public async Task<ActionResult> Informacije(int bolnicaId)
    {
        var bolnica = await Context.Bolnica.FindAsync(bolnicaId);
        
        if(bolnica == null)
            return NotFound($"Bolnica sa ID-jem {bolnicaId} ne postoji");

        var p = await Context.Zaposlenje.Where(p => p.Bolnica == bolnica)
        .Select(p => new
        {
            p.Lekar,
            p.Specijalnost
        }).ToListAsync();

        return Ok(p);
    }

    [HttpGet("PostojeBezLicence/{bolnicaId}")]
    public async Task<ActionResult> PostojeBezLicence(int bolnicaId)
    {
        var bolnica = await Context.Bolnica.FindAsync(bolnicaId);
        
        if(bolnica == null)
            return NotFound($"Bolnica sa ID-jem {bolnicaId} ne postoji");
        
        var postoji = await Context.Zaposlenje
        .AnyAsync(p => p.Bolnica == bolnica && p.Lekar!.DatLic == null);

        if(!postoji)
            return NotFound($"Ne postoje lekari bez licence u bolnici {bolnicaId}");
        else
            return Ok($"Postoje lekari bez licence u bolnici {bolnicaId}");
    }
}
