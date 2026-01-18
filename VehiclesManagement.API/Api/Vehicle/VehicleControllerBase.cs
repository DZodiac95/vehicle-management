using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;

namespace VehiclesManagement.API.Api.Vehicle
{
    [ApiController]
    [Route("api/vehicle")]
    public class VehicleControllerBase : ControllerBase
    {
        protected readonly IVehicleService _vehicleService;
        public VehicleControllerBase(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }
    }
}
