namespace WebTemplate.Models;

public class Aplikacija
{
    [Key]
    public int ID { get; set; }
    public required string Naziv { get; set; }
    public required string ImeProizvodjaca { get; set; }
    public DateTime DatumIzdavanja { get; set; }
    public double MesecnaPretplata { get; set; }
    [JsonIgnore]
    public List<Pretplata>? Pretplate { get; set; }
}