namespace AspireVue.Application.DTOs;

public record MemoDto(int Id, string Title, string Content, bool IsCompleted, DateTime CreatedAt);
public record CreateMemoDto(string Title, string Content);
public record UpdateMemoDto(string Title, string Content, bool IsCompleted);
