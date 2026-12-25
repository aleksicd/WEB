namespace WebTemplate.Models;

public class Korisnik
{
    [Key]
    public int ID { get; set; } 
    public required string Ime { get; set; }
    public required string Prezime { get; set; }
    [Length(13, 13)]
    public required string JMBG { get; set; }
    public required string Email { get; set; }
    public required string Sifra { get; set; }
    [JsonIgnore]
    public List<Pretplata>? Pretplate { get; set; }
}