using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.Business.Services
{
    public interface IVehicleTypeService
    {
        Task<List<VehicleTypeResponse>> GetAllVehicleTypes();
    }
}
