namespace WebTemplate.Models;

public class IsporucenMaterijal
{
    [Key]
    public int ID { get; set; }
    public int Kolicina { get; set; }
    public DateTime DatIsporuke { get; set; }
    [ForeignKey("StovaristeFK")]
    public Stovariste? S { get; set; }
    [ForeignKey("MaterijalFK")]
    public Materijal? M { get; set; }
}