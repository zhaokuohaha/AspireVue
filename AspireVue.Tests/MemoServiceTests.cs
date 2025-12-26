using AspireVue.Application.DTOs;
using AspireVue.Application.Services;
using AspireVue.Domain.Entities;
using AspireVue.Domain.Interfaces;
using Moq;
using Xunit;

namespace AspireVue.Tests;

public class MemoServiceTests
{
    private readonly Mock<IMemoRepository> _mockRepo;
    private readonly MemoService _service;

    public MemoServiceTests()
    {
        _mockRepo = new Mock<IMemoRepository>();
        _service = new MemoService(_mockRepo.Object);
    }

    [Fact]
    public async Task CreateMemo_ShouldReturnMemoDto_WhenSuccessful()
    {
        // Arrange
        var userId = 1;
        var dto = new CreateMemoDto("Test Title", "Test Content");
        var memo = new Memo
        {
            Id = 1,
            Title = dto.Title,
            Content = dto.Content,
            UserId = userId,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Memo>()))
            .Callback<Memo>(m => m.Id = 1)
            .ReturnsAsync(memo);

        // Act
        var result = await _service.CreateMemoAsync(userId, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.Content, result.Content);
        Assert.False(result.IsCompleted);
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<Memo>()), Times.Once);
    }

    [Fact]
    public async Task GetMyMemos_ShouldReturnList_WhenMemosExist()
    {
        // Arrange
        var userId = 1;
        var memos = new List<Memo>
        {
            new Memo { Id = 1, Title = "M1", UserId = userId },
            new Memo { Id = 2, Title = "M2", UserId = userId }
        };

        _mockRepo.Setup(r => r.GetByUserIdAsync(userId))
            .ReturnsAsync(memos);

        // Act
        var result = await _service.GetMyMemosAsync(userId);

        // Assert
        Assert.Equal(2, result.Count());
    }
}
