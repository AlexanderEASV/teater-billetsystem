namespace Teater.Api.Dtos;

public class BestillingDto
{
    public int BestillingId { get; set; }
    public string Bestillingsnummer { get; set; } = "";
    public string Status { get; set; } = "";
    public string ForestillingTitel { get; set; } = "";
    public DateTime Tidspunkt { get; set; }
    public DateTime UdloeberKl { get; set; }
    public List<PladsDto> Pladser { get; set; } = new();
    public decimal TotalPris { get; set; }
}