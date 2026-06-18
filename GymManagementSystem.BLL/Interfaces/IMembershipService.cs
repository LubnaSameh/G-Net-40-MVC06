using GymManagementSystem.BLL.DTOs;

namespace GymManagementSystem.BLL.Interfaces;

public interface IMembershipService
{
    Task<IEnumerable<MembershipDto>> GetAllMembershipsAsync();
    Task CreateMembershipAsync(int memberId, int planId, DateTime startDate, DateTime endDate);
}
