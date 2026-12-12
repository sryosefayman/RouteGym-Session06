using System.ComponentModel.DataAnnotations;
using RouteGym.Models;

namespace RouteGym.ViewModels;

public class MemberViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
}

public class MemberDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public string? PlanName { get; set; }
    public string? MembershipStatus { get; set; }
    public string? MembershipStartDate { get; set; }
    public string? MembershipEndDate { get; set; }
}

public class CreateMemberViewModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters.")]
    [RegularExpression(@"^[\p{L} ]+$", ErrorMessage = "Name can contain letters and spaces only.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Phone must be a valid Egyptian number (010/011/012/015 + 8 digits).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required.")]
    [Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    [Display(Name = "Profile photo")]
    public IFormFile? PhotoFile { get; set; }

    [Required(ErrorMessage = "Building number is required.")]
    [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000.")]
    [Display(Name = "Building number")]
    public int? BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 characters.")]
    [RegularExpression(@"^[\p{L}\p{N} ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 characters.")]
    [RegularExpression(@"^[\p{L}\p{N} ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
    public string City { get; set; } = string.Empty;
}

public class UpdateMemberViewModel
{
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(100, ErrorMessage = "Email can't be longer than 100 characters.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required.")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$",
        ErrorMessage = "Phone must be a valid Egyptian number (010/011/012/015 + 8 digits).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Building number is required.")]
    [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000.")]
    [Display(Name = "Building number")]
    public int? BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 characters.")]
    [RegularExpression(@"^[\p{L}\p{N} ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 characters.")]
    [RegularExpression(@"^[\p{L}\p{N} ]+$", ErrorMessage = "Letters, numbers and spaces only.")]
    public string City { get; set; } = string.Empty;
}
