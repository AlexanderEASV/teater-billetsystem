using System.ComponentModel.DataAnnotations;

namespace Teater.Api.Dtos;

public class OpretForestillingDto
{
    [Required] public string Titel { get; set; } = "";
    public string Beskrivelse {get ; set; } = "";
    [Range(1, 2)] public int SalId {get; set; }
    [Range(1, 10000)] public decimal PrisA { get; set; }
    [Range(1, 10000)] public decimal PrisB { get; set; }
    [Range(1, 10000)] public decimal PrisC { get; set; }
    [MinLength(1)] public List<DateTime> Tidspunkter { get; set; } = new();}