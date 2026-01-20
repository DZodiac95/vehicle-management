using AutoMapper;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Repository.Interfaces;

namespace VehiclesManagement.Business.Services
{
    public class VehicleTypeService : IVehicleTypeService
    {
        private readonly IMapper _mapper;
        private readonly IVehicleTypeRepository _vehicleTypeRepository;
        public VehicleTypeService(IMapper mapper, IVehicleTypeRepository vehicleTypeRepository)
        {
            _mapper = mapper;
            _vehicleTypeRepository = vehicleTypeRepository;
        }
        public async Task<List<VehicleTypeResponse>> GetAllVehicleTypes()
        {
            var types = await _vehicleTypeRepository.GetAllAsync();
            return _mapper.Map<List<VehicleTypeResponse>>(types);
        }
    }
}
