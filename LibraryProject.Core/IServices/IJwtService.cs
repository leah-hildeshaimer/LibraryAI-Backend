using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryProject.Core.IServices
{
    public interface IJwtService
    {
        // מקבל משתמש ומחזיר טוקן מוצפן

            string GenerateToken(string username, string role, int userId, int? memberId);
    }

}

