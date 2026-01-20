using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.Business.Services
{
    public interface IVehicleService
    {
        Task AddVehicle(AddVehicleRequest v);
        Task UpdateVehicle(UpdateVehicleRequest v);
        Task DeleteVehicle(Guid vehicleId);
        Task<List<VehicleResponse>> GetVehicles();
        Task<VehicleResponse> GetVehicleById(Guid vehicleId);
        Task<List<VehicleResponse>> SearchVehicles(string input);
    }
}
