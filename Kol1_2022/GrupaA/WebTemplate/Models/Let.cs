namespace WebTemplate.Models;

public class Let
{
    [Key]
    public int ID { get; set; }
    public DateTime VremePoletanja { get; set; }
    public DateTime VremeSletanja { get; set; }
    public int BrojPutnika { get; set; }
    [ForeignKey("LetelicaFK")]
    public Letelica? Letelica { get; set; }
    [ForeignKey("AerodromPolaskaFK")]
    public Aerodrom? PolazniAerodrom { get; set; }
    [ForeignKey("AerodromDolaskaFK")]
    public Aerodrom? DolazniAerodrom { get; set; }
}