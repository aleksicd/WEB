namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class BolnicaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public BolnicaController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajBolnicu")]
    public async Task<ActionResult> DodajBolnicu([FromBody] Bolnica b)
    {
        try
        {
            await Context.Bolnica.AddAsync(b);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Bolnica {b.ID} kreirana");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
