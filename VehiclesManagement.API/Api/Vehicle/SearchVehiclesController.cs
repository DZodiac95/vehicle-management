using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.API.Api.Vehicle
{
    public class SearchVehiclesController : VehicleControllerBase
    {
        public SearchVehiclesController(IVehicleService vehicleService) : base(vehicleService)
        {
        }

        [Authorize]
        [HttpGet("search/{input}")]
        [ProducesResponseType(typeof(List<VehicleResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<VehicleResponse>>> SearchVehicles(string input)
        {
            var lst = await _vehicleService.SearchVehicles(input);
            return Ok(lst);
        }
    }
}
