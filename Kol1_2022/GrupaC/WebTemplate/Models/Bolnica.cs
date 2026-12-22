namespace WebTemplate.Models;

public class Bolnica
{
    [Key]
    public int ID { get; set; }
    public required string Naziv { get; set; }
    public required string Lokacija { get; set; }
    public int BrOdeljenja { get; set; }
    public int BrOsoblja { get; set; }
    public int BrTelefona { get; set; }
    [JsonIgnore]
    public List<Zaposlenje>? Zaposlenja { get; set; }
}