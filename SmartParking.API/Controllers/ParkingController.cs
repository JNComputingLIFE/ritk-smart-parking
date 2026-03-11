using Microsoft.AspNetCore.Mvc;
using SmartParking.API.DTOs;


namespace SmartParking.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ParkingController : ControllerBase
{
    [HttpGet("all")]
    public IActionResult GetAllParkingSpots()
    {
        var parks = new List<ParkingSpotDto>
        {
            new() { Id = 1, Name = "A1", Status = "Available" },
            new() { Id = 2, Name = "B1", Status = "Occupied" }
        };
        return Ok(parks);
    }
}