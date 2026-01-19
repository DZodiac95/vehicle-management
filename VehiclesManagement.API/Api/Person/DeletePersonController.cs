using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;

namespace VehiclesManagement.API.Api.Person
{
    public class DeletePersonController : PersonControllerBase
    {
        public DeletePersonController(IPersonService personService) : base(personService)
        {
        }

        [Authorize]
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            await _personService.DeletePerson(id);
            return Ok();
        }
    }
}
