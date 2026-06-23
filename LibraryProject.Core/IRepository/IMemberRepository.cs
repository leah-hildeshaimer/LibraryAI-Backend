using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryProject.Core.IRepository
{
    using LibraryProject.Core.Models;

   
        public interface IMemberRepository
        {
            Task<IEnumerable<Member>> GetAllAsync();
            Task<Member> GetByIdAsync(int id);
            Task AddAsync(Member member);
            Task UpdateAsync(Member member);
            Task DeleteAsync(int id);
            Task<bool> HasActiveLoansAsync(int memberId);
        }
    
}

