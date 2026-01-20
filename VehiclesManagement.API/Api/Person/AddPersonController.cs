using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Person
{
    public class AddPersonController : PersonControllerBase
    {
        public AddPersonController(IPersonService personService) : base(personService)
        {
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(PersonResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<PersonResponse>> AddPerson([FromBody]AddPersonRequest person)
        {
            var addedPerson = await _personService.AddPerson(person);
            return Ok(addedPerson);
        }
    }
}
