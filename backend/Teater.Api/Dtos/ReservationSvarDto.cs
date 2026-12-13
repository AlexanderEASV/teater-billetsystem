namespace Teater.Api.Dtos;

public class ReservationSvarDto
{
    public string Status { get; set; } = "";
    public int BestillingId { get; set; }
    public DateTime UdloeberKl { get; set; }
}