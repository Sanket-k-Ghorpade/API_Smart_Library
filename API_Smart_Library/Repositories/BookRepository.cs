using API_Smart_Library.Data;
using API_Smart_Library.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Smart_Library.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Book> CreateAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Books.FirstOrDefaultAsync(b => b.BookId == id);
            if (existing != null)
            {
                _context.Books.Remove(existing);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task<Book> UpdateAsync(Book book)
        {
            _context.Entry(book).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<IEnumerable<Book>> GetByAuthorAsync(string author)
        {
            // Note: Depending on your model relationships, you might need to include related data.
            // For example: .Include(b => b.Author)
            return await _context.Books
                .Where(b => b.Author.AuthorName.Contains(author)) // Using Contains for partial matches
                .ToListAsync();
        }

        public async Task<Book> GetByTitleAsync(string title)
        {
            return await _context.Books.FirstOrDefaultAsync(b => b.BookTitle == title);
        }
    }
}