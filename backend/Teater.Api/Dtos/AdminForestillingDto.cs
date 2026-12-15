namespace Teater.Api.Dtos;

public class AdminForestillingDto
{
    public int Id { get; set; }
    public string Titel { get; set; } = "";
    public string SalNavn { get; set; } = "";
    public bool SalgAabent { get; set; }
}