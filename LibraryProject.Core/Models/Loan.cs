using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryProject.Core.Models
    {
        public class Loan : BaseModel
        {
            public int BookId { get; set; }
            public Book Book { get; set; }
            public int MemberId { get; set; }
            public Member Member { get; set; }
            public DateTime LoanDate { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
            [Column(TypeName = "decimal(10,2)")]
            public decimal? Fine { get; set; }
    }
    }
