using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryProject.Core.Resources
{
    // מה שמחזירים לפרונטאנד — בלי סיסמה!
    public class UserResource
    {
        public int Id { get; set; }
        public string Email { get; set; } 
        public string Role { get; set; }
    }

    // מה שמקבלים מהפרונטאנד בעת Login/Register
    public class LoginRequest
    {
        public string Email { get; set; } 
        public string Password { get; set; } // סיסמה גולמית — רק לקלט!
    }

    public class RegisterRequest
    {
        public string Email { get; set; } 
        public string Password { get; set; }
        public string Role { get; set; }
        public string? FullName { get; set; }   
        public string? PhoneNumber { get; set; }   
    }
}