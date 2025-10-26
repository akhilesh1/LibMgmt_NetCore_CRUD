using LibMgmt.Models;
using System.Data;
using System.Linq;

namespace LibMgmt.Service
{
    public interface IBookRepository
    {
        Task<Book> GetByIdAsync(int id);

        Task<List<Book>> GetAllAsync();

        Task AddAsync(Book book);

        Task UpdateAsync(Book book);

        Task DeleteAsync(int id);

    }
}
