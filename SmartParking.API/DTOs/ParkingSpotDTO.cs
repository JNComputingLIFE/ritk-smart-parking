namespace SmartParking.API.DTOs;

public class ParkingSpotDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}