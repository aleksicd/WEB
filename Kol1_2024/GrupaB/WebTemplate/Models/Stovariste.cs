namespace WebTemplate.Models;

public class Stovariste
{
    [Key]
    public int ID { get; set; }
    public required string Naziv { get; set; }
    public required string Adresa { get; set; }
    public required string BrTel { get; set; }
    [JsonIgnore]
    public List<IsporucenMaterijal>? IM { get; set; }
    public List<Materijal>? Materijali { get; set; }
}