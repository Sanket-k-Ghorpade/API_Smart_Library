using API_Smart_Library.Models;

namespace API_Smart_Library.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();

        Task<User> GetByIdAsync(int id);

        Task<User> UpdateAsync(User user);

        Task<bool> DeleteAsync(int id);

        Task<User> CreateAsync(User user);
    }
}
