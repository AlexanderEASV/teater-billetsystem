using System.ComponentModel.DataAnnotations;

namespace Teater.Api.Dtos;

public class LoginDto
{
    [Required] public string Brugernavn { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}