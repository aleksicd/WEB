namespace WebTemplate.Models;

public class Knjiga
{
    [Key]
    public int ID { get; set; }
    public required string Naslov { get; set; }
    public required string Autor { get; set; }
    public int GodIzdavanja { get; set; }
    public required string Izdavac { get; set; }
    public int ISBN { get; set; }
    [JsonIgnore]
    public List<IzdavanjeKnjiga>? IK { get; set; }
    [JsonIgnore]
    public List<Biblioteka>? Biblioteke { get; set; }
}