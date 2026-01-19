using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class DeleteVehicleController : VehicleControllerBase
    {
        public DeleteVehicleController(IVehicleService vehicleService) : base(vehicleService)
        {
        }

        [Authorize]
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> DeleteVehicle(Guid id)
        {
            await _vehicleService.DeleteVehicle(id);
            return Ok();
        }
    }
}
