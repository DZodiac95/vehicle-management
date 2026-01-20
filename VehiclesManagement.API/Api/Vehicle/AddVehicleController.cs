using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.CustomExceptions;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Requests.Vehicle;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class AddVehicleController : VehicleControllerBase
    {
        public AddVehicleController(IVehicleService vehicleService) : base(vehicleService)
        {
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> AddVehicle([FromBody] AddVehicleRequest vehicle)
        {
            try
            {
                await _vehicleService.AddVehicle(vehicle);
                return Ok();
            }
            catch (VehicleNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidDataException ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
