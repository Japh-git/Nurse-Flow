using NurseQ.Domain.Entities;

namespace NurseQ.Domain.Interfaces;

public interface INurseRepository
{
    Task<Nurse?> GetByUsernameAsync(string username);
    Task<Nurse?> GetByIdAsync(Guid id);
    Task<IEnumerable<Nurse>> GetAllActiveAsync();
    Task<Nurse> CreateAsync(Nurse nurse);
}
