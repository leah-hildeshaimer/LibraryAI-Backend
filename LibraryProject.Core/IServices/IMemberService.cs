using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LibraryProject.Core.Resources;

namespace LibraryProject.Core.IServices
{
    // החוזה של שכבת הלוגיקה העסקית
    // ה-Controller מכיר רק את זה — לא יודע איך זה ממומש!
    public interface IMemberService
    {
        // שליפת כל החברים
        Task<IEnumerable<MemberResource>> GetAllAsync();

        // שליפת חבר ספציפי
        Task<MemberResource> GetByIdAsync(int id);

        // הוספת חבר חדש
        Task AddAsync(MemberResource memberResource);

        // עדכון פרטי חבר
        Task UpdateAsync(int id, MemberResource memberResource);

        // מחיקת חבר — כולל בדיקה שאין לו ספרים!
        Task DeleteAsync(int id);
    }
}
