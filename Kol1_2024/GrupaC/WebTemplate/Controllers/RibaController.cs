namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class RibaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public RibaController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajRibu")]
    public async Task<ActionResult> DodajRDodajRibuezervoar([FromBody] Riba r)
    {
        try
        {
            await Context.Riba.AddAsync(r);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Dodata riba {r.ID}");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
