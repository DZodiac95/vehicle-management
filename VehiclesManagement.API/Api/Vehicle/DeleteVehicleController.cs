using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.CustomExceptions;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class DeleteVehicleController : VehicleControllerBase
    {
        public DeleteVehicleController(IVehicleService vehicleService) : base(vehicleService)
        {
        }

        [Authorize]
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteVehicle(Guid id)
        {
            try
            {
                await _vehicleService.DeleteVehicle(id);
                return Ok();
            }
            catch (VehicleNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
