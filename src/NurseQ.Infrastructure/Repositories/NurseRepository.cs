using Microsoft.EntityFrameworkCore;
using NurseQ.Domain.Entities;
using NurseQ.Domain.Interfaces;
using NurseQ.Infrastructure.Data;

namespace NurseQ.Infrastructure.Repositories;

public class NurseRepository : INurseRepository
{
    private readonly NurseQDbContext _context;

    public NurseRepository(NurseQDbContext context)
    {
        _context = context;
    }

    public async Task<Nurse?> GetByUsernameAsync(string username)
    {
        return await _context.Nurses
            .FirstOrDefaultAsync(n => n.Username == username);
    }

    public async Task<Nurse?> GetByIdAsync(Guid id)
    {
        return await _context.Nurses.FindAsync(id);
    }

    public async Task<IEnumerable<Nurse>> GetAllActiveAsync()
    {
        return await _context.Nurses
            .Where(n => n.IsActive)
            .OrderBy(n => n.LastName)
            .ToListAsync();
    }

    public async Task<Nurse> CreateAsync(Nurse nurse)
    {
        nurse.Id = Guid.NewGuid();
        _context.Nurses.Add(nurse);
        await _context.SaveChangesAsync();
        return nurse;
    }
}
