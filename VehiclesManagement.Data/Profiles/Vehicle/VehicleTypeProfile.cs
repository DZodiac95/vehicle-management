using AutoMapper;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Data.Models;

namespace VehiclesManagement.Data.Profiles.Vehicle
{
    internal class VehicleTypeProfile : Profile
    {
        public VehicleTypeProfile() {
            CreateMap<VehicleType, VehicleTypeResponse>();
        }
    }
}
