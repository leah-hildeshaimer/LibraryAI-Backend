using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using LibraryProject.Core.IRepository;
using LibraryProject.Core.IServices;
using LibraryProject.Core.Models;
using LibraryProject.Core.Resources;

namespace LibraryProject.Service
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public LoanService(ILoanRepository loanRepository, IBookRepository bookRepository, IMapper mapper)
        {
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LoanResource>> GetAllAsync()
        {
            var loans = await _loanRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<LoanResource>>(loans);
        }

        public async Task<LoanResource> GetByIdAsync(int id)
        {
            var loan = await _loanRepository.GetByIdAsync(id);
            return _mapper.Map<LoanResource>(loan);
        }
        // שליפת כל ההשאלות של חבר מסוים
        public async Task<IEnumerable<LoanResource>> GetByMemberAsync(int memberId)
        {
            var loans = await _loanRepository.GetLoansByMemberAsync(memberId);
            return _mapper.Map<IEnumerable<LoanResource>>(loans);
        }
        public async Task BorrowBookAsync(int bookId, int memberId) // ✅ פרמטרים פשוטים
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null)
                throw new Exception("הספר לא נמצא");
            if (!book.IsAvailable)
                throw new Exception("הספר כבר מושאל");

            var memberLoans = await _loanRepository.GetLoansByMemberAsync(memberId);
            if (memberLoans.Count(l => l.ReturnDate == null) >= 3)
                throw new Exception("לחבר יש כבר 3 ספרים מושאלים");

            var loan = new Loan
            {
                BookId = bookId,
                MemberId = memberId,
                LoanDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14)
            };

            book.IsAvailable = false;
            await _bookRepository.UpdateAsync(book);
            await _loanRepository.AddAsync(loan);
        }
        public async Task ReturnBookAsync(int loanId)
        {
            var loan = await _loanRepository.GetByIdAsync(loanId);
            if (loan == null)
                throw new Exception("ההשאלה לא נמצאה");

            // חישוב קנס אם באיחור
            loan.ReturnDate = DateTime.Now;
            if (DateTime.Now > loan.DueDate)
            {
                var daysLate = (DateTime.Now - loan.DueDate).Days;
                loan.Fine = daysLate * 5; // 5 ש"ח ליום
            }

            // עדכון הספר כזמין
            loan.Book.IsAvailable = true;
            await _bookRepository.UpdateAsync(loan.Book);

            await _loanRepository.UpdateAsync(loan);
        }
    }
}
