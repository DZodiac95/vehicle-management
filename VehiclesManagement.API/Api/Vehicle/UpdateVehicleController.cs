using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class UpdateVehicleController : VehicleControllerBase
    {
        public UpdateVehicleController(IVehicleService vehicleService) : base(vehicleService)
        {
        }

        [Authorize]
        [HttpPut]
        public async Task<ActionResult<VehicleResponse>> UpdateVehicle([FromBody] UpdateVehicleRequest vehicle)
        {
            var updatedVehicle = await _vehicleService.UpdateVehicle(vehicle);
            return Ok(updatedVehicle);
        }
    }
}
