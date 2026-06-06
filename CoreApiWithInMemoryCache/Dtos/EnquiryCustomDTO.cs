namespace CoreApiWithInMemoryCache.Dtos
{
    public class EnquiryCustomDTO
    {
        public int EnqId { get; set; }

        public DateTime? EnquiryDate { get; set; }

        public int? BranchId { get; set; }

        public string? CandidatesName { get; set; }

        public string? Gender { get; set; }
    }
}
