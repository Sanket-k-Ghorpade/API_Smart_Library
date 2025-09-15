using API_Smart_Library.Models;

namespace API_Smart_Library.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllAsync();

        Task<User> GetByIdAsync(int id);

        Task<User> UpdateAsync(User user);

        Task<bool> DeleteAsync(int id);

        Task<User> CreateAsync(User user);
    }
}
