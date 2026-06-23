using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace LibraryProject.Core.Models
    {
        public class Book : BaseModel
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string? ISBN { get; set; }
            public bool IsAvailable { get; set; }
            public string? Description { get; set; }
            public string? AgeGroup { get; set; }
            public string? CoverImageUrl { get; set; }

    }
}
