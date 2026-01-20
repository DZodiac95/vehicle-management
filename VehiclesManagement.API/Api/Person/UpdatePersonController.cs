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

        [HttpPut]
        [ProducesResponseType(typeof(PersonResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PersonResponse>> UpdatePerson([FromBody] UpdatePersonRequest person)
        {
            try
            {
                var updatedPerson = await _personService.UpdatePerson(person);
                return Ok(updatedPerson);
            }
            catch (NotFoundException ex)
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
