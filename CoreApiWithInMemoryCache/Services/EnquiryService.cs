using AutoMapper;
using CoreApiWithInMemoryCache.Dtos;
using CoreApiWithInMemoryCache.Models;
using CoreApiWithInMemoryCache.Repository;
using Microsoft.EntityFrameworkCore;

namespace CoreApiWithInMemoryCache.Services
{
    public class EnquiryService : IEnquiryService
    {

        IRepository<TblEnquiry> enquiryRepo;
        IRepository<TblTrianing> trainingRepo;
        IRepository<TblQualification> qualificationRepo;
        IMapper mapper;
        public EnquiryService(IMapper mapper,IRepository<TblEnquiry> enquiryRepo,IRepository<TblTrianing> trainingRepo, IRepository<TblQualification> qualificationRepo)
        {

            this.mapper = mapper;
            this.enquiryRepo= enquiryRepo;
            this.trainingRepo= trainingRepo;
            this.qualificationRepo= qualificationRepo;
        }

        public async Task<List<EnquiryCustomDTO>> GetCustomEnquiries()
        {
            List<TblEnquiry> lst=await enquiryRepo.GetAllAsync();
            var data=mapper.Map<List<EnquiryCustomDTO>>(lst);
            return data;
        }

        public async Task<List<EnquiryDto>> GetEnquiries()
        {
            List<TblEnquiry> lst = await enquiryRepo.GetAllAsync();
            var data = mapper.Map<List<EnquiryDto>>(lst);
            return data;

            //List<TblEnquiry> lst = await db.TblEnquiries.ToListAsync();
            //List<EnquiryDto> enquirylist=new List<EnquiryDto>();
            //foreach(var e in lst)
            //{
            //    enquirylist.Add(new EnquiryDto()
            //    {
            //        EnqId = e.EnqId,
            //        Birthdate = e.Birthdate,
            //        BranchId = e.BranchId,
            //        CandidatesName = e.CandidatesName,
            //        EmailAddress = e.EmailAddress,
            //        EnquiryDate = e.EnquiryDate,
            //        EnquiryFor = e.EnquiryFor,
            //        Gender = e.Gender,
            //        LocalAddress = e.LocalAddress,
            //        MobileNumber = e.MobileNumber,
            //        QualificationId = e.QualificationId,
            //        Sources = e.Sources,
            //        Training = e.Training,
            //    });

            //}
            //return   enquirylist;
        }

        public async Task<QualificationDto> GetQualification(int id)
        {
            List<TblEnquiry> enquiries =   enquiryRepo.GetAllAsync().Result .Where(e => e.QualificationId.Equals(id)).ToList();
           
            TblQualification q =await qualificationRepo.GetByIdAsync(id);
            string name = q.QualificationName;
            q.TblEnquiries = enquiries;
            var data = mapper.Map<QualificationDto>(q);
            return data;
        }

        public async Task<List<QualificationDto>> GetQualifications()
        {
            List<TblQualification> lst = await qualificationRepo.GetAllAsync();
            var data = mapper.Map<List<QualificationDto>>(lst);
            return data;
        }

        public async Task<List<TopicDto>> GetTrainings()
        {

            List<TblTrianing> lst=await trainingRepo.GetAllAsync();
            var data = mapper.Map<List<TopicDto>>(lst);
            return data;
            
        }
    }
}
