using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.CustomExceptions;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Person
{
    public class GetPersonController : PersonControllerBase
    {
        public GetPersonController(IPersonService personService) : base(personService)
        {
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(PersonResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PersonResponse>> GetPerson(Guid id)
        {
            try
            {
                var person = await _personService.GetPersonById(id);
                return Ok(person);
            }
            catch (PersonNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
