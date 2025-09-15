using API_Smart_Library.Models;

namespace API_Smart_Library.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();

        Task<Book> GetByIdAsync(int id);

        Task<Book> UpdateAsync(Book book);

        Task<bool> DeleteAsync(int id);

        Task<Book> CreateAsync(Book book);

        Task<Book> GetByTitleAsync(string title);

        Task<IEnumerable<Book>> GetByAuthorAsync(string author);
    }
}
