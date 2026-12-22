namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class PotrosacController : ControllerBase
{
    public IspitContext Context { get; set; }

    public PotrosacController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajPotrosaca")]
    public async Task<ActionResult> DodajPotrosaca([FromBody] Potrosac p)
    {
        try
        {
            await Context.Potrosac.AddAsync(p);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Potrosac {p.ID} kreirana");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
