using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Person
{
    public class UpdatePersonController : PersonControllerBase
    {
        public UpdatePersonController(IPersonService personService) : base(personService)
        {
        }

        [Authorize]
        [HttpPut]
        public async Task<ActionResult<PersonResponse>> UpdatePerson([FromBody] UpdatePersonRequest person)
        {
            var updatedPerson = await _personService.UpdatePerson(person);
            return Ok(updatedPerson);
        }
    }
}
