using Microsoft.EntityFrameworkCore;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.BLL.Services;

public class MembershipService : IMembershipService
{
    private readonly ApplicationDbContext _context;

    public MembershipService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MembershipDto>> GetAllMembershipsAsync()
    {
        return await _context.Memberships
            .Include(m => m.Member)
            .Include(m => m.Plan)
            .Select(m => new MembershipDto
            {
                Id = m.Id,
                MemberName = m.Member.Name,
                PlanName = m.Plan.Name,
                StartDate = m.StartDate,
                EndDate = m.EndDate
            })
            .ToListAsync();
    }

    public async Task CreateMembershipAsync(int memberId, int planId, DateTime startDate, DateTime endDate)
    {
        var membership = new Membership
        {
            MemberId = memberId,
            PlanId = planId,
            StartDate = startDate,
            EndDate = endDate
        };

        _context.Memberships.Add(membership);
        await _context.SaveChangesAsync();
    }
}
