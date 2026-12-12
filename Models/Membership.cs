using System.ComponentModel.DataAnnotations.Schema;

namespace RouteGym.Models;

public class Membership
{
    public int Id { get; set; }

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int PlanId { get; set; }
    public Plan Plan { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [NotMapped]
    public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
}
