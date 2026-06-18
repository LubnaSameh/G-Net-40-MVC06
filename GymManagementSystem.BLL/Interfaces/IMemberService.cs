using GymManagementSystem.BLL.DTOs;

namespace GymManagementSystem.BLL.Interfaces;

public interface IMemberService
{
    Task<IEnumerable<MemberDto>> GetAllMembersAsync();
    Task<MemberDetailsDto?> GetMemberDetailsAsync(int id);
    Task<HealthRecordDto?> GetHealthRecordAsync(int id);
    Task CreateMemberAsync(CreateMemberDto dto);
    Task UpdateMemberAsync(UpdateMemberDto dto);
    Task DeleteMemberAsync(int id);
    Task UpdateHealthRecordAsync(int memberId, decimal height, decimal weight, string bloodType, string? note);
}
