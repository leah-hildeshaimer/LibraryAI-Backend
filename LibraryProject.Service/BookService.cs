using AutoMapper;
using LibraryProject.Core.IRepository;
using LibraryProject.Core.IServices;
using LibraryProject.Core.Models;
using LibraryProject.Core.Resources;
namespace LibraryProject.Service
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public BookService(IBookRepository bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        // ✅ AddAsync מעודכן — מביא תמונה לפני השמירה
        public async Task AddAsync(BookResource bookResource)
        {
            var book = _mapper.Map<Book>(bookResource);
            // CoverImageUrl כבר מגיע מוכן מהפרונטאנד!
            await _bookRepository.AddAsync(book);
        }

        // שאר הפונקציות — ללא שינוי
        public async Task<IEnumerable<BookResource>> GetAllAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<BookResource>>(books);
        }

        public async Task<BookResource> GetByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            return _mapper.Map<BookResource>(book);
        }

        public async Task UpdateAsync(int id, BookResource bookResource)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            book.Title = bookResource.Title;
            book.Author = bookResource.Author;
            book.IsAvailable = bookResource.IsAvailable;
            await _bookRepository.UpdateAsync(book);
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                throw new Exception("הספר לא נמצא");
            if (!book.IsAvailable)
                throw new Exception("לא ניתן למחוק ספר שמושאל כרגע");
            await _bookRepository.DeleteAsync(id);
        }
    }
}