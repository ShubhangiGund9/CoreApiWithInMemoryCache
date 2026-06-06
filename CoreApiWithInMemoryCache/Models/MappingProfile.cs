using AutoMapper;
using CoreApiWithInMemoryCache.Dtos;

namespace CoreApiWithInMemoryCache.Models
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<TblEnquiry, EnquiryDto>();
            CreateMap<TblEnquiry, EnquiryCustomDTO>();
            CreateMap<TblQualification, QualificationDto>();
                //.ForMember(d => d.Enquiries, op => op.MapFrom(s => s.TblEnquiries))
                //.ReverseMap();

            //CreateMap<TblTrianing, TopicDto>();
            CreateMap<TblTrianing, TopicDto>()
                .ForMember(d => d.TopicId, op => op.MapFrom(s => s.TrainingId))
                .ForMember(d => d.TopicName, op => op.MapFrom(s => s.TrainingName)).ReverseMap();
        }
    }
}
