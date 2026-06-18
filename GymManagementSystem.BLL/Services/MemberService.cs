using Microsoft.EntityFrameworkCore;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.BLL.Services;

public class MemberService : IMemberService
{
    private readonly ApplicationDbContext _context;

    public MemberService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
    {
        return await _context.Members
            .Select(m => new MemberDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString(),
                Photo = m.Photo
            })
            .ToListAsync();
    }

    public async Task<MemberDetailsDto?> GetMemberDetailsAsync(int id)
    {
        var member = await _context.Members
            .Include(m => m.Memberships)
                .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (member == null) return null;

        var activeMembership = member.Memberships
            .Where(m => m.StartDate <= DateTime.Now && m.EndDate >= DateTime.Now)
            .OrderByDescending(m => m.EndDate)
            .FirstOrDefault();

        return new MemberDetailsDto
        {
            Name = member.Name,
            PlanName = activeMembership?.Plan.Name,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender.ToString(),
            DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
            MembershipStartDate = activeMembership?.StartDate.ToString("yyyy-MM-dd"),
            MembershipEndDate = activeMembership?.EndDate.ToString("yyyy-MM-dd"),
            BuildingNumber = member.BuildingNumber,
            City = member.City,
            Street = member.Street,
            Address = $"{member.BuildingNumber} {member.Street}, {member.City}"
        };
    }

    public async Task<HealthRecordDto?> GetHealthRecordAsync(int id)
    {
        var hr = await _context.HealthRecords.FirstOrDefaultAsync(h => h.MemberId == id);
        if (hr == null) return null;

        return new HealthRecordDto
        {
            Height = hr.Height,
            Weight = hr.Weight,
            BloodType = hr.BloodType,
            Note = hr.Note
        };
    }

    public async Task CreateMemberAsync(CreateMemberDto dto)
    {
        var member = new Member
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            BuildingNumber = dto.BuildingNumber,
            City = dto.City,
            Street = dto.Street,
            Photo = dto.Photo
        };

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        var healthRecord = new HealthRecord
        {
            MemberId = member.Id,
            Height = dto.Height,
            Weight = dto.Weight,
            BloodType = dto.BloodType,
            Note = dto.Note
        };

        _context.HealthRecords.Add(healthRecord);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateMemberAsync(UpdateMemberDto dto)
    {
        var member = await _context.Members.FindAsync(dto.Id);
        if (member == null) return;

        if (!string.IsNullOrEmpty(dto.Name)) member.Name = dto.Name;
        if (!string.IsNullOrEmpty(dto.Photo)) member.Photo = dto.Photo;
        member.Email = dto.Email;
        member.Phone = dto.Phone;
        member.BuildingNumber = dto.BuildingNumber;
        member.City = dto.City;
        member.Street = dto.Street;

        _context.Members.Update(member);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateHealthRecordAsync(int memberId, decimal height, decimal weight, string bloodType, string? note)
    {
        var hr = await _context.HealthRecords.FirstOrDefaultAsync(h => h.MemberId == memberId);
        if (hr == null) return;

        hr.Height = height;
        hr.Weight = weight;
        hr.BloodType = bloodType;
        hr.Note = note;

        _context.HealthRecords.Update(hr);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteMemberAsync(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null) return;

        _context.Members.Remove(member);
        await _context.SaveChangesAsync();
    }
}
