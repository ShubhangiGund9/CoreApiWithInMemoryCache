using CoreApiWithInMemoryCache.Models;

namespace CoreApiWithInMemoryCache.Dtos
{
    public class EnquiryDto
    {
        public int EnqId { get; set; }

        public DateOnly? EnquiryDate { get; set; }

        public int? BranchId { get; set; }

        public string? CandidatesName { get; set; }

        public string? Gender { get; set; }

        public string? LocalAddress { get; set; }

        public string? EmailAddress { get; set; }

        public string? MobileNumber { get; set; }

        public DateOnly? Birthdate { get; set; }

        public int? QualificationId { get; set; }

        public string? EnquiryFor { get; set; }

        public string? Sources { get; set; }

        public string? Training { get; set; }

        public virtual QualificationDto? Qualification { get; set; }
    }
}
