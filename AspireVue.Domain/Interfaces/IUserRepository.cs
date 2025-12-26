using AspireVue.Domain.Entities;

namespace AspireVue.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User> CreateAsync(User user);
    Task<bool> ExistsAsync(string username);
}
