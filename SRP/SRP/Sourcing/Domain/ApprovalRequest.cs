namespace SRP.Sourcing.Domain
{
    public class ApprovalRequest
    {
        public int Id { get; set; }
        public string Requester { get; set; }
        public string Details { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string Status { get; set; } // e.g., Pending, Approved, Rejected

        override public string ToString()
        {
            return $"ID={Id}, Requester={Requester}, Status={Status}, SubmittedAt={SubmittedAt}, Details={Details}";
        }
    }
}
