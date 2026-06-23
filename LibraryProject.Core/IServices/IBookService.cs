using LibraryProject.Core.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryProject.Core.IServices
{
    public interface IBookService
    {
        Task<IEnumerable<BookResource>> GetAllAsync();
        Task<BookResource> GetByIdAsync(int id);
        Task AddAsync(BookResource bookResource);
        Task UpdateAsync(int id, BookResource bookResource);
        Task DeleteAsync(int id);
        
    }
}
