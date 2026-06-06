using CoreApiWithInMemoryCache.Dtos;
using CoreApiWithInMemoryCache.Models;
using CoreApiWithInMemoryCache.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CoreApiWithInMemoryCache.Controllers
{
   // [Route("api/[controller]")]
    [ApiController]
    public class EnquiryApiController : ControllerBase
    {
        IEnquiryService enquiryService;
        ICacheService cacheService;
        public EnquiryApiController(IEnquiryService enquiryService,ICacheService cacheService)
        {
            this.enquiryService = enquiryService;
            this.cacheService = cacheService;
        }
        [HttpGet]
        [Route("api/enquiry")]
        public async Task<List<EnquiryDto>> GetEnquiries()
        {
            var cacheData = await cacheService.GetData<List<EnquiryDto>>("enquiries");
            if (cacheData != null)
            {
                return cacheData;
            }

            List<EnquiryDto> lst= await enquiryService.GetEnquiries();
            var expirationTime = DateTimeOffset.Now.AddMinutes(5.0);
            cacheData = lst;
            cacheService.SetData<IEnumerable<EnquiryDto>>("enquiries", cacheData, expirationTime);
            return lst;
        }

        [HttpGet]
        [Route("api/enquirylist")]
        public async Task<List<EnquiryCustomDTO>> GetListEnquiries()
        {
            return await enquiryService.GetCustomEnquiries();
        }


        [HttpGet]
        [Route("api/training")]
        public async Task< List<TopicDto>> GetTrainings()
        {

            var cacheData = await cacheService.GetData<List<TopicDto>>("trainings");
            if (cacheData != null)
            {
                return cacheData;
            }

            List<TopicDto> lst=await enquiryService.GetTrainings();
            var expirationTime = DateTimeOffset.Now.AddMinutes(5.0);
            cacheData = lst;
            cacheService.SetData<IEnumerable<TopicDto>>("trainings", cacheData, expirationTime);
            return lst;
        }


        [HttpGet]
        [Route("api/qualification")]
        public async Task<List<QualificationDto>> GetQualifications()
        {
            return await enquiryService.GetQualifications();
        }


        [HttpGet]
        [Route("api/qualification/{id}")]
        public async Task<QualificationDto>  GetQualification(int id)
        {
            return await enquiryService.GetQualification(id);
        }

    }
}
