using CoreApiWithInMemoryCache.Models;

namespace CoreApiWithInMemoryCache.Dtos
{
    public class QualificationDto
    {
        public int QualificationId { get; set; }

        public string? QualificationName { get; set; }

        public virtual ICollection<EnquiryDto> Enquiries { get; set; }


    }
}
