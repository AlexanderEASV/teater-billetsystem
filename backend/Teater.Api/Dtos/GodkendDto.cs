using System.ComponentModel.DataAnnotations;

namespace Teater.Api.Dtos;

public class GodkendDto
{
    [Required] public string Navn { get; set; } = "";

    [Required]
    [RegularExpression(@"^\d{8}$")]
    public string Telefon { get; set; } = "";

    public List<int> BoernePladsIder { get; set; } = new();
}