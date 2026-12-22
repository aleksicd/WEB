namespace WebTemplate.Models;

public class PotrosacNaPodrucju
{
    [Key]
    public int ID { get; set; }
    public int KorisnickiBr { get; set; }
    public DateTime PotpisanUgovor { get; set; }
    public int BrBrojila { get; set; }
    [ForeignKey("DistributivnoPodrucjeFK")]
    public DistributivnoPodrucje? Dp { get; set; }
    [ForeignKey("PotrosacFK")]
    public Potrosac? P { get; set; }
}