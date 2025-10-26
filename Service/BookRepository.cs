using LibMgmt.Models;
using Microsoft.EntityFrameworkCore;

namespace LibMgmt.Service
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDBContext _dbContext;
        public BookRepository(AppDBContext appDBContext)
        {
                _dbContext = appDBContext;
        }
        public async Task AddAsync(Book book)
        {
            _dbContext.Books.Add(book);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id) 
        {
            var book=await _dbContext.Books.Where(b => b.Id == id).FirstOrDefaultAsync();
            if(book!=null)
                _dbContext.Books.Remove(book);
            await _dbContext.SaveChangesAsync();
        }

        public Task<List<Book>> GetAllAsync()
        {
            return _dbContext.Books.ToListAsync();
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task UpdateAsync(Book book)
        {
            _dbContext.Books.Update(book);
            await _dbContext.SaveChangesAsync();
        }
    }
}
