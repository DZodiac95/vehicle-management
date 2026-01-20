using VehiclesManagement.Persistence.Models;
using VehiclesManagement.Repository.Interfaces;

namespace VehiclesManagement.Repository.Implementations
{
    public class VehicleTypeRepository : Repository<VehicleType>, IVehicleTypeRepository
    {
        public VehicleTypeRepository(VehiclesManagementContext context) : base(context)
        {
        }
    }
}
