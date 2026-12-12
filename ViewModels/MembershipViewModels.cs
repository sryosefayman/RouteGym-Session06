using System.ComponentModel.DataAnnotations;

namespace RouteGym.ViewModels;

public class MembershipViewModel
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int RemainingDays { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class CreateMemberShipViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a member.")]
    [Display(Name = "Member")]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a plan.")]
    [Display(Name = "Plan")]
    public int PlanId { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start date")]
    public DateTime StartDate { get; set; } = DateTime.Today;
}
