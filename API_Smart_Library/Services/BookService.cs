using API_Smart_Library.Models;
using API_Smart_Library.Repositories;

namespace API_Smart_Library.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Book> CreateAsync(Book book)
        {
            return await _bookRepository.CreateAsync(book);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _bookRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _bookRepository.GetAllAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<Book> UpdateAsync(Book book)
        {
            return await _bookRepository.UpdateAsync(book);
        }

        public async Task<IEnumerable<Book>> GetByAuthorAsync(string author)
        {
            return await _bookRepository.GetByAuthorAsync(author);
        }

        public async Task<Book> GetByTitleAsync(string title)
        {
            return await _bookRepository.GetByTitleAsync(title);
        }
    }
}
