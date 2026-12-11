namespace Teater.Api.Entities;

public class Opforelse
{
    public int Id { get; set; }
    public int ForestillingId { get; set; }
    public Forestilling? Forestilling { get; set; }
    public DateTime Tidspunkt { get; set; }
}