using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.CustomExceptions;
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                await _personService.DeletePerson(id);
                return Ok();
            }
            catch (PersonNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
