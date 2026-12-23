namespace WebTemplate.Models;

public class IzdavanjeKnjiga
{
    [Key]
    public int ID { get; set; }
    public DateTime DatumIzdavanja { get; set; }
    public DateTime DatumVracanja { get; set; }
    [ForeignKey("BibliotekaFK")]
    public Biblioteka? B { get; set; }
    [ForeignKey("KnjigaFK")]
    public Knjiga? K { get; set; }
}