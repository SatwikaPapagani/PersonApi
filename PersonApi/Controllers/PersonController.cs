using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PersonApi;

namespace PersonApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        [HttpGet("experience")]
        public string GetExperience(int age)
        {
            ExperienceService service = new ExperienceService();
            return service.GetExperienceMessage(new Person { Age = age });
        }

        [HttpPost("experience")]
        public ExperienceResponse GetExperienceFromPerson([FromBody] Person person)
        {
            ExperienceService service = new ExperienceService();
            string result = service.GetExperienceMessage(person);

            return new ExperienceResponse 
            { 
                Message = result 
            };
        }
    }
}
