namespace Teater.Api.Entities;

public class Plads
{
    public int Id { get; set; }
    
    public int SalId { get; set; }
    public Sal? Sal { get; set; }

    public string Omraade { get; set; } = "";
    public int Raekke { get; set; }
    public int Nummer { get; set; }
    public string Kategori { get; set; } = "";
}