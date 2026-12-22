namespace WebTemplate.Models;

public class Zaposlenje
{
    [Key]
    public int ID { get; set; }
    public int IDbroj { get; set; }
    public DateTime DatPotpisivanjaUgovora { get; set; }
    public required string Specijalnost { get; set; }
    [ForeignKey("BolnicaFK")]
    public Bolnica? Bolnica { get; set; }
    [ForeignKey("LekarFK")]
    public Lekar? Lekar { get; set; }
}