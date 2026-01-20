using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.CustomExceptions;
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
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VehicleResponse>> GetVehicleById(Guid id)
        {
            try
            {
                var vehicle = await _vehicleService.GetVehicleById(id);
                return Ok(vehicle);
            }
            catch (VehicleNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
