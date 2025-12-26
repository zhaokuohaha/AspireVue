using AspireVue.Application.DTOs;

namespace AspireVue.Application.Interfaces;

public interface IMemoService
{
    Task<IEnumerable<MemoDto>> GetMyMemosAsync(int userId);
    Task<MemoDto> CreateMemoAsync(int userId, CreateMemoDto dto);
    Task UpdateMemoAsync(int userId, int memoId, UpdateMemoDto dto);
    Task DeleteMemoAsync(int userId, int memoId);
}
