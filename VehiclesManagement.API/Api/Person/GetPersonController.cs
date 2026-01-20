using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;
using PersonObject = VehiclesManagement.Data.Models.Person;

namespace VehiclesManagement.API.Api.Person
{
    public class GetPersonController : PersonControllerBase
    {
        public GetPersonController(IPersonService personService) : base(personService)
        {
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(PersonObject), StatusCodes.Status200OK)]
        public async Task<ActionResult<PersonResponse>> GetPerson(Guid id)
        {
            try
            {
                var person = await _personService.GetPersonById(id);
                return Ok(person);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
