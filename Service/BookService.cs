using LibMgmt.Models;

namespace LibMgmt.Service
{
    public class BookService
    {
        private IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<Book> GetBookByID(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<List<Book>> GetAllBooksAsync()
        {
            return await _bookRepository.GetAllAsync();
        }

        public async Task<bool> AddBookAsync(Book book)
        {
            try
            {
                // Business logic/validation
                if (string.IsNullOrWhiteSpace(book.Title) ||
                    string.IsNullOrWhiteSpace(book.Author))
                {
                    return false;
                }


                await _bookRepository.AddAsync(book);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            try
            {
                // Check if book exists
            

                // Business validation
                if (string.IsNullOrWhiteSpace(book.Title) ||
                    string.IsNullOrWhiteSpace(book.Author))
                {
                    return false;
                }


                await _bookRepository.UpdateAsync(book);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            try
            {

                await _bookRepository.DeleteAsync(id);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
