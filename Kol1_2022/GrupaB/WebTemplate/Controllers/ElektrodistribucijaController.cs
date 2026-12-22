namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class ElektrodistribucijaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public ElektrodistribucijaController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajEd")]
    public async Task<ActionResult> DodajEp([FromBody] Elektrodistribucija Ed)
    {
        try
        {
            await Context.Elektrodistribucija.AddAsync(Ed);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Elektrodistribucija {Ed.ID} kreirana");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
