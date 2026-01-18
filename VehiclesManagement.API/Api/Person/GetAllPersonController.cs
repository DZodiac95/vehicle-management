using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Person
{
    public class GetAllPersonController : PersonControllerBase
    {
        public GetAllPersonController(IPersonService personService) : base(personService)
        {
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(List<PersonResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PersonResponse>>> GetAllPerson()
        {
            var persons = await _personService.GetPersons();
            return Ok(persons);
        }
    }
}
