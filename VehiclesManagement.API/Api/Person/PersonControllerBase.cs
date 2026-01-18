using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;

namespace VehiclesManagement.API.Api.Person
{
    [ApiController]
    [Route("api/person")]
    public class PersonControllerBase : ControllerBase
    {
        protected readonly IPersonService _personService;
        public PersonControllerBase(IPersonService personService)
        {
            _personService = personService;
        }
    }
}
