namespace Teater.Api.Entities;

public class BestiltPlads
{
    public int Id { get; set; }
    
    public int BestillingId { get; set; }
    public Bestilling? Bestilling { get; set; }
    
    public int OpforelseId { get; set; }
    public Opforelse? Opforelse { get; set; }    
    public int PladsId { get; set; }
    public Plads? Plads { get; set; }
    
    public bool ErBarn { get; set; }
    
}