using System.ComponentModel.DataAnnotations;

namespace RouteGym.Models;

public class Member
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Phone must be a valid Egyptian number (010/011/012/015).")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = new();

    public DateTime JoinDate { get; set; }

    public byte[]? Photo { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
