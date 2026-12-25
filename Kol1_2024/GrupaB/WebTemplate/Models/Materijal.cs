namespace WebTemplate.Models;

public class Materijal
{
    [Key]
    public int ID { get; set; }
    public int Sifra { get; set; }
    public required string Naziv { get; set; }
    public double Cena { get; set; }
    public required string Proizvodjac { get; set; }
    [JsonIgnore]
    public List<IsporucenMaterijal>? IM { get; set; }
    [JsonIgnore]
    public List<Stovariste>? S { get; set; }
}