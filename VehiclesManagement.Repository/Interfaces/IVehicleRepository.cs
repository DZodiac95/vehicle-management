using VehiclesManagement.Persistence.Models;

namespace VehiclesManagement.Repository.Interfaces
{
    public interface IVehicleRepository : IRepository<Vehicle>
    {
        List<Vehicle> SearchVehicles(string input);
    }
}
