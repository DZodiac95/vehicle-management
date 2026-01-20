using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.CustomExceptions;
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UpdatePerson([FromBody] UpdatePersonRequest person)
        {
            try
            {
                await _personService.UpdatePerson(person);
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
