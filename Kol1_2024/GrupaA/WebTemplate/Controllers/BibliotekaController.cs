namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class BibliotekaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public BibliotekaController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajBiblioteku")]
    public async Task<ActionResult> DodajBiblioteku([FromBody] Biblioteka b)
    {
        try
        {
            await Context.B.AddAsync(b);
            await Context.SaveChangesAsync();

            return StatusCode(201, $"Biblioteka {b.ID} kreirana");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
