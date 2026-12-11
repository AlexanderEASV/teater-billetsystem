namespace Teater.Api.Entities;

public class Bestilling
{
    public int Id { get; set; }
    public int OpforelseId { get; set; }
    public Opforelse? Opforelse { get; set; }
    public string Navn { get; set; } = "";
    public string Telefon  { get; set; } = "";
    public string Bestillingsnummer { get; set; } = ""; 
    public string Status { get; set; } = "";
    public DateTime UdloeberKl { get; set; }
}