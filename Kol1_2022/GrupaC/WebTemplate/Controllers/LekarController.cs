namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class LekarController : ControllerBase
{
    public IspitContext Context { get; set; }

    public LekarController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajLekara")]
    public async Task<ActionResult> DodajLekara([FromBody] Lekar l)
    {
        try
        {
            await Context.Lekar.AddAsync(l);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Lekar {l.ID} kreiran");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
