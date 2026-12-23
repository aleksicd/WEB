namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class IzdavanjeKnjigeController : ControllerBase
{
    public IspitContext Context { get; set; }

    public IzdavanjeKnjigeController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("IznajmiKnjigu/{idBiblioteke}/{idKnjige}")]
    public async Task<ActionResult> IznajmiKnjigu(int idBiblioteke, int idkidKnjige)
    {
        try
        {
            var b = await Context.B.FindAsync(idBiblioteke);

            if(b == null)
                return NotFound();

            var k = await Context.K.FindAsync(idkidKnjige);

            if(k == null)
                return NotFound();

            var ik = new IzdavanjeKnjiga
            {
                B = b,
                K = k,
                DatumIzdavanja = DateTime.Now,
                DatumVracanja = new DateTime(3000, 1, 1)
            };

            await Context.IK.AddAsync(ik);
            await Context.SaveChangesAsync();

            return StatusCode(201, ik);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("VratiKnjigu/{idIK}")]
    public async Task<ActionResult> VratiKnjigu(int idIK)
    {
        var ik = await Context.IK.FindAsync(idIK);

        if(ik == null)
            return NotFound();
        
        ik.DatumVracanja = DateTime.Now;

        await Context.SaveChangesAsync();

        return Ok(ik);
    }

    [HttpGet("UkupnoIzdato")]
    public async Task<ActionResult> UkupnoIzdato()
    {
        var broj = await Context.IK.CountAsync(ik => ik.DatumVracanja == new DateTime(3000, 1, 1));

        return Ok(broj);
    }

    [HttpGet("Najcitaniji")]
    public async Task<ActionResult> Najcitaniji()
    {
        var a = await Context.IK.GroupBy(ik => ik.K!.Autor)
        .Select(g => new
        {
            Autor = g.Key,
            BrojIzdavanja = g.Count()
        })
        .OrderByDescending(ik => ik.BrojIzdavanja)
        .FirstOrDefaultAsync();

        return Ok(a);
    }
}
