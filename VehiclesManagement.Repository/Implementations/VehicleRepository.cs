using Microsoft.EntityFrameworkCore;
using VehiclesManagement.Persistence.Models;
using VehiclesManagement.Repository.Interfaces;

namespace VehiclesManagement.Repository.Implementations
{
    public class VehicleRepository : Repository<Vehicle>, IVehicleRepository
    {
        public VehicleRepository(VehiclesManagementContext context) : base(context)
        {
        }

        public List<Vehicle> SearchVehicles(string input)
        {
            return _dbSet.Where(v => v.VehicleLicensePlate.Contains(input)).ToList();
        }
    }
}
