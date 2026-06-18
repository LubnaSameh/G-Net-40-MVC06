using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Presentation.ViewModels;

public class CreateMembershipViewModel
{
    [Required(ErrorMessage = "Member is required")]
    public int MemberId { get; set; }

    [Required(ErrorMessage = "Plan is required")]
    public int PlanId { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "End date is required")]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(1);

    public List<MemberSelectViewModel> Members { get; set; } = new();
    public List<PlanSelectViewModel> Plans { get; set; } = new();
}

public class MemberSelectViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class PlanSelectViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
