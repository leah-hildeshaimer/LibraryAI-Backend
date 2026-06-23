using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryProject.Core.Resources
{
    public class BorrowRequest
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
    }
}
