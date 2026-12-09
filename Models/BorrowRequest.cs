namespace IdentityDemoAPp.Models
{
    public enum RequestStatus { Pending = 0, Approved = 1, Rejected = 2, Returned = 3 }
    public class BorrowRequest
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public DateTime RequestedOn { get; set; } = DateTime.UtcNow;
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public DateTime? DecidedOn { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
