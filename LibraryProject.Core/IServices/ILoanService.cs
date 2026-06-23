using LibraryProject.Core.Resources;

namespace LibraryProject.Core.IServices
{
    public interface ILoanService
    {
        Task<IEnumerable<LoanResource>> GetAllAsync();
        Task<LoanResource> GetByIdAsync(int id);
        Task<IEnumerable<LoanResource>> GetByMemberAsync(int memberId); // ← חדש!
        Task ReturnBookAsync(int loanId);
        Task BorrowBookAsync(int bookId, int memberId); // ✅ במקום LoanResource
    }
}