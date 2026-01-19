using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class GetAllVehicleController : VehicleControllerBase
    {
        public GetAllVehicleController(IVehicleService vehicleService) : base(vehicleService)
        {
        }

        [Authorize]
        [HttpGet("all")]
        [ProducesResponseType(typeof(List<VehicleResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<VehicleResponse>>> GetAllVehicle()
        {
            var vehicles = await _vehicleService.GetVehicles();
            return Ok(vehicles);
        }
    }
}
