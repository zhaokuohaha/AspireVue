using AspireVue.Domain.Entities;
using AspireVue.Domain.Interfaces;
using AspireVue.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AspireVue.Infrastructure.Repositories;

public class MemoRepository : IMemoRepository
{
    private readonly AppDbContext _context;

    public MemoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Memo>> GetByUserIdAsync(int userId)
    {
        return await _context.Memos
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<Memo?> GetByIdAsync(int id)
    {
        return await _context.Memos.FindAsync(id);
    }

    public async Task<Memo> CreateAsync(Memo memo)
    {
        _context.Memos.Add(memo);
        await _context.SaveChangesAsync();
        return memo;
    }

    public async Task UpdateAsync(Memo memo)
    {
        _context.Entry(memo).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Memo memo)
    {
        _context.Memos.Remove(memo);
        await _context.SaveChangesAsync();
    }
}
