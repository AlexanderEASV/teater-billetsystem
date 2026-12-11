namespace Teater.Api.Entities;

public class Medarbejder
{
    public int Id { get; set; }
    public string Brugernavn { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Rolle  { get; set; } = "";
}
