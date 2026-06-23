
    using global::LibraryProject.Core.IRepository;
    using global::LibraryProject.Core.Models;
    using LibraryProject.Core.IRepository;
    using LibraryProject.Core.Models;
    using Microsoft.EntityFrameworkCore;

    namespace LibraryProject.Data.Resources
    {
        public class LoanRepository : ILoanRepository
        {
            private readonly LibraryContext _context;

            public LoanRepository(LibraryContext context)
            {
                _context = context;
            }

            public async Task<IEnumerable<Loan>> GetAllAsync()
                => await _context.Loans
                    .Include(l => l.Book)
                    .Include(l => l.Member)
                    .ToListAsync();

            public async Task<Loan> GetByIdAsync(int id)
                => await _context.Loans
                    .Include(l => l.Book)
                    .Include(l => l.Member)
                    .FirstOrDefaultAsync(l => l.Id == id);

            public async Task<IEnumerable<Loan>> GetLoansByMemberAsync(int memberId)
                => await _context.Loans
                    .Where(l => l.MemberId == memberId)
                    .Include(l => l.Book)
                    .ToListAsync();

            public async Task AddAsync(Loan loan)
            {
                await _context.Loans.AddAsync(loan);
                await _context.SaveChangesAsync();
            }

            public async Task UpdateAsync(Loan loan)
            {
                _context.Loans.Update(loan);
                await _context.SaveChangesAsync();
            }

            public async Task DeleteAsync(int id)
            {
                var loan = await GetByIdAsync(id);
                _context.Loans.Remove(loan);
                await _context.SaveChangesAsync();
            }
        }
    }
