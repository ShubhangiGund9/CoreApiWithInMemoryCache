using CoreApiWithInMemoryCache.Dtos;
using CoreApiWithInMemoryCache.Models;

namespace CoreApiWithInMemoryCache.Services
{
    public interface IEnquiryService
    {
        Task<List<QualificationDto>> GetQualifications();
        Task<QualificationDto> GetQualification(int id);
        Task<List<EnquiryDto>> GetEnquiries();
        Task<List<TopicDto>> GetTrainings();
        Task<List<EnquiryCustomDTO>> GetCustomEnquiries();
    }
}
