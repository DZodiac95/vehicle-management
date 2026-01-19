using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class GetVehicleByIdController : VehicleControllerBase
    {
        public GetVehicleByIdController(IVehicleService vehicleService) : base(vehicleService)
        {
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(VehicleResponse), StatusCodes.Status200OK)]
        public async Task<ActionResult<VehicleResponse>> GetVehicleById(Guid id)
        {
            var vehicle = await _vehicleService.GetVehicleById(id);
            return Ok(vehicle);
        }
    }
}
