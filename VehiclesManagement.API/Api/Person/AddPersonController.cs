using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.CustomExceptions;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Requests.Person;

namespace VehiclesManagement.API.Api.Person
{
    public class AddPersonController : PersonControllerBase
    {
        public AddPersonController(IPersonService personService) : base(personService)
        {
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AddPerson([FromBody]AddPersonRequest person)
        {
            try
            {
                await _personService.AddPerson(person);
                return Ok();
            }
            catch (PersonNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
