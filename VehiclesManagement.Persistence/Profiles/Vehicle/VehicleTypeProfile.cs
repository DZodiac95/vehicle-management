using AutoMapper;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Persistence.Models;

namespace VehiclesManagement.Persistence.Profiles.Vehicle
{
    internal class VehicleTypeProfile : Profile
    {
        public VehicleTypeProfile() {
            CreateMap<VehicleType, VehicleTypeResponse>();
        }
    }
}
