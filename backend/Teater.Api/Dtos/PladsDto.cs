namespace Teater.Api.Dtos;

public class PladsDto
{
    public int Id { get; set; }
    public string Omraade { get; set; } = "";
    public int Raekke { get; set; }
    public int Nummer { get; set; }
    public string Kategori { get; set; } = "";
    public decimal Pris { get; set; }
    public bool Optaget { get; set; }
}