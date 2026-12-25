namespace WebTemplate.Models;

public class Pretplata
{
    [Key]
    public int ID { get; set; }
    [Length(15, 15)]
    public required string KljucPretplate { get; set; }
    public DateTime DatumPretplate { get; set; }
    public int BrojMeseci { get; set; }
    [NotMapped]
    public DateTime DatumIsteka => DatumPretplate.AddMonths(BrojMeseci);
    [ForeignKey("KorisnikFK")]
    public Korisnik? K { get; set; }
    [ForeignKey("AplikacijaFK")]
    public Aplikacija? A { get; set; }
}