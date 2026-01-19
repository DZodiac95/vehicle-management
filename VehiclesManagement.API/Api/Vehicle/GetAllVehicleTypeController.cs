using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class GetAllVehicleTypeController : VehicleTypeControllerBase
    {
        public GetAllVehicleTypeController(IVehicleTypeService vehicleTypeService) : base(vehicleTypeService)
        {
        }

        [Authorize]
        [HttpGet("all")]
        [ProducesResponseType(typeof(List<VehicleTypeResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<VehicleTypeResponse>> GetAllVehicleTypes()
        {
            var type = await _vehicleTypeService.GetAllVehicleTypes();
            return Ok(type);
        }
    }
}
