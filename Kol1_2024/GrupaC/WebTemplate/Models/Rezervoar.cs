namespace WebTemplate.Models;

public class Rezervoar
{
    [Key]
    public int ID { get; set; }
    [Length(6, 6)]
    public required string Sifra { get; set; }
    public double Zapremina { get; set; }
    public double Temperatura { get; set; }
    public DateTime DatCiscenja { get; set; }
    public int FrekvencijaCiscenja { get; set; }
    public int Kapacitet { get; set; }
    [JsonIgnore]
    public RibaURezervoaru? RUR { get; set; }
    public List<Riba>? Ribe { get; set; }
}