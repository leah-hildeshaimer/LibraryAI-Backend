using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryProject.Core.Models
{
    public class User : BaseModel
    // ירושה מ-BaseModel — מקבלים Id ו-CreatedAt בחינם!
    {

        public string Email { get; set; } // ✅ חדש — במקום Username

        // שומרים את הHash של הסיסמה — לעולם לא הסיסמה עצמה!
        public string PasswordHash { get; set; }

        // "Admin" או "User" — מחרוזת פשוטה
        public string Role { get; set; }
        

        // ✅ קשר ל-Member — nullable כי Admin אין לו Member
        public int? MemberId { get; set; }
        public Member? Member { get; set; }

    }
}
