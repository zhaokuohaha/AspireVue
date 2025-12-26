using AspireVue.Application.DTOs;
using AspireVue.Application.Interfaces;
using AspireVue.Domain.Entities;
using AspireVue.Domain.Interfaces;

namespace AspireVue.Application.Services;

public class MemoService : IMemoService
{
    private readonly IMemoRepository _memoRepository;

    public MemoService(IMemoRepository memoRepository)
    {
        _memoRepository = memoRepository;
    }

    public async Task<IEnumerable<MemoDto>> GetMyMemosAsync(int userId)
    {
        var memos = await _memoRepository.GetByUserIdAsync(userId);
        return memos.Select(m => new MemoDto(m.Id, m.Title, m.Content, m.IsCompleted, m.CreatedAt));
    }

    public async Task<MemoDto> CreateMemoAsync(int userId, CreateMemoDto dto)
    {
        var memo = new Memo
        {
            Title = dto.Title,
            Content = dto.Content,
            UserId = userId,
            IsCompleted = false
        };

        await _memoRepository.CreateAsync(memo);
        return new MemoDto(memo.Id, memo.Title, memo.Content, memo.IsCompleted, memo.CreatedAt);
    }

    public async Task UpdateMemoAsync(int userId, int memoId, UpdateMemoDto dto)
    {
        var memo = await _memoRepository.GetByIdAsync(memoId);
        if (memo == null || memo.UserId != userId)
        {
            throw new Exception("备忘录未找到或无权访问");
        }

        memo.Title = dto.Title;
        memo.Content = dto.Content;
        memo.IsCompleted = dto.IsCompleted;
        memo.UpdatedAt = DateTime.UtcNow;

        await _memoRepository.UpdateAsync(memo);
    }

    public async Task DeleteMemoAsync(int userId, int memoId)
    {
        var memo = await _memoRepository.GetByIdAsync(memoId);
        if (memo == null || memo.UserId != userId)
        {
            throw new Exception("备忘录未找到或无权访问");
        }

        await _memoRepository.DeleteAsync(memo);
    }
}
