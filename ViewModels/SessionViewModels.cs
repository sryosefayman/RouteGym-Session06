using System.ComponentModel.DataAnnotations;

namespace RouteGym.ViewModels;

public class SessionViewModel
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public TimeSpan Duration { get; set; }
    public string TimeRangeDisplay { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class CreateSessionViewModel
{
    [Required(ErrorMessage = "Description is required.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters.")]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Choose a trainer.")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }

    [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25.")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    [Display(Name = "Starts")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [Display(Name = "Ends")]
    public DateTime? EndDate { get; set; }
}

public class UpdateSessionViewModel
{
    [Required(ErrorMessage = "Description is required.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters.")]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Choose a trainer.")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    [Display(Name = "Starts")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [Display(Name = "Ends")]
    public DateTime? EndDate { get; set; }
}
