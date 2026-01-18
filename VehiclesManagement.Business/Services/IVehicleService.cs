using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Data.Models;

namespace VehiclesManagement.Business.Services
{
    public interface IVehicleService
    {
        Task<VehicleResponse> AddVehicle(AddVehicleRequest v);
        Task<VehicleResponse> UpdateVehicle(UpdateVehicleRequest v);
        Task DeleteVehicle(Guid vehicleId);
        Task<List<VehicleResponse>> GetVehicles();
        Task<VehicleResponse> GetVehicleById(Guid vehicleId);
        Task<List<VehicleResponse>> SearchVehicles(string input);
    }
}
