namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class StovaristeController : ControllerBase
{
    public IspitContext Context { get; set; }

    public StovaristeController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajStovariste")]
    public async Task<ActionResult> DodajStovariste([FromBody] Stovariste s)
    {
        try
        {
            await Context.S.AddAsync(s);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Stovariste {s.ID} dodato u bazu");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
