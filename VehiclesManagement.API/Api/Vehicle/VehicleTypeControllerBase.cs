using Microsoft.AspNetCore.Mvc;
using VehiclesManagement.Business.Services;

namespace VehiclesManagement.API.Api.Vehicle
{
    [ApiController]
    [Route("api/vehicle-type")]
    public class VehicleTypeControllerBase : ControllerBase
    {
        protected readonly IVehicleTypeService _vehicleTypeService;
        public VehicleTypeControllerBase(IVehicleTypeService vehicleTypeService)
        {
            _vehicleTypeService = vehicleTypeService;
        }
    }
}
