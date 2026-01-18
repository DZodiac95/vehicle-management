using AutoMapper;
using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;
using VehicleObject = VehiclesManagement.Data.Models.Vehicle;

namespace VehiclesManagement.Data.Profiles.Vehicle
{
    public class VehicleProfile : Profile
    {
        public VehicleProfile()
        {
            CreateMap<VehicleObject, VehicleResponse>();
            CreateMap<AddVehicleRequest, VehicleObject>()
                .ForMember(dest => dest.VehicleId, opt => opt.MapFrom(src => Guid.NewGuid()));
            CreateMap<UpdateVehicleRequest, VehicleObject>()
                .ForMember(dest => dest.VehicleId, opt => opt.Ignore());
        }
    }
}
