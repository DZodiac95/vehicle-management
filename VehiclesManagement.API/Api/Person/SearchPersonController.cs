using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Person
{
    public class SearchPersonController : PersonControllerBase
    {
        public SearchPersonController(IPersonService personService) : base(personService)
        {
        }

        [Authorize]
        [HttpGet("search/{name}")]
        [ProducesResponseType(typeof(List<PersonResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PersonResponse>>> SearchPersons(string name)
        {
            var lst = await _personService.SearchPerson(name);
            return Ok(lst);
        }
    }
}
