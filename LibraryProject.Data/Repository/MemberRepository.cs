using LibraryProject.Core.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LibraryProject.Core.IRepository;
using LibraryProject.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryProject.Data.Resources
{
    // מממש את החוזה שהגדרנו ב-IMemberRepository
    public class MemberRepository : IMemberRepository
    {
        private readonly LibraryContext _context;

        public MemberRepository(LibraryContext context)
        {
            _context = context; // חיבור ל-DB
        }

        // שליפת כל החברים מהטבלה
        public async Task<IEnumerable<Member>> GetAllAsync()
            => await _context.Members.ToListAsync();

        // שליפת חבר לפי ID
        public async Task<Member> GetByIdAsync(int id)
            => await _context.Members.FindAsync(id);

        // הוספת חבר חדש לטבלה
        public async Task AddAsync(Member member)
        {
            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
        }

        // עדכון פרטי חבר קיים
        public async Task UpdateAsync(Member member)
        {
            _context.Members.Update(member);
            await _context.SaveChangesAsync();
        }

        // מחיקת חבר לפי ID
        public async Task DeleteAsync(int id)
        {
            var member = await GetByIdAsync(id);
            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
        }

        // בדיקה אם לחבר יש השאלות פעילות (ספרים שלא הוחזרו)
        // זה נקרא לוגיקה עסקית — לא נותנים למחוק חבר עם ספרים!
        public async Task<bool> HasActiveLoansAsync(int memberId)
            => await _context.Loans
                .AnyAsync(l => l.MemberId == memberId && l.ReturnDate == null);
    }
}
