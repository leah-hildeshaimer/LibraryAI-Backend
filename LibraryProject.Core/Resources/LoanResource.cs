namespace LibraryProject.Core.Resources
{
    public class LoanResource
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }    // ← חדש!
        public string BookAuthor { get; set; }   // ← חדש!
        public int MemberId { get; set; }
        public string MemberName { get; set; }   // ← חדש!
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal? Fine { get; set; }
    }
}