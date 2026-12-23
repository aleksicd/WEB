namespace WebTemplate.Models;

public class Biblioteka
{
    [Key]
    public int ID { get; set; }
    public required string Naziv { get; set; }
    public required string Adresa { get; set; }
    public required string Email { get; set; }
    public List<Knjiga>? Knjige { get; set; }
    [JsonIgnore]
    public List<IzdavanjeKnjiga>? IK { get; set; }
}