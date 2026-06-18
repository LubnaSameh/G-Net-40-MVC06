namespace GymManagementSystem.BLL.DTOs;

public class MembershipDto
{
    public int Id { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive => EndDate >= DateTime.Today;
}
