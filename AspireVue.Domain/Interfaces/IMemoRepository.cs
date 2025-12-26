using AspireVue.Domain.Entities;

namespace AspireVue.Domain.Interfaces;

public interface IMemoRepository
{
    Task<IEnumerable<Memo>> GetByUserIdAsync(int userId);
    Task<Memo?> GetByIdAsync(int id);
    Task<Memo> CreateAsync(Memo memo);
    Task UpdateAsync(Memo memo);
    Task DeleteAsync(Memo memo);
}
