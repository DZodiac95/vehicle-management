using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class AddVehicleController : VehicleControllerBase
    {
        public AddVehicleController(IVehicleService vehicleService) : base(vehicleService)
        {
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<VehicleResponse>> AddVehicle([FromBody] AddVehicleRequest vehicle)
        {
            var addedVehicle = await _vehicleService.AddVehicle(vehicle);
            return Ok(addedVehicle);
        }
    }
}
