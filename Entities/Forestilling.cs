namespace Teater.Api.Entities;

public class Forestilling
{
    public int Id { get; set; }
    
    public int SalId { get; set; }
    public Sal? Sal { get; set; }

    public string Titel { get; set; } = "";
    public string Beskrivelse { get; set; } = "";
        
    public decimal PrisA { get; set; }
    public decimal PrisB { get; set; }
    public decimal PrisC { get; set; }
        
    public bool SalgAabent { get; set; }
}