namespace Teater.Api.Dtos;

public class ForestillingDto
{
	public int Id { get; set; }
	public string Titel { get; set; } = "";
	public string Beskrivelse { get; set; } = "";
	public string SalNavn { get; set; } = "";
	public List<DateTime> Datoer { get; set; } = new();
	public bool HarLedigeBilletter { get; set; }
}