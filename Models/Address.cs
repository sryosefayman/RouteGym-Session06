using Microsoft.EntityFrameworkCore;

namespace RouteGym.Models;

[Owned]
public class Address
{
    public int BuildingNumber { get; set; }
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}
