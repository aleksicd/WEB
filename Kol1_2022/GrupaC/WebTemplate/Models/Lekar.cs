namespace WebTemplate.Models;

public class Lekar
{
    [Key]
    public int ID { get; set; }
    public required string Ime { get; set; }
    public required string Prezime { get; set; }
    public DateTime DatRodj { get; set; }
    public DateTime DatDipl { get; set; }
    public DateTime? DatLic { get; set; }
    [JsonIgnore]
    public List<Zaposlenje>? Zaposlenja { get; set; }
}