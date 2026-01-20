using AutoMapper;
using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Persistence.Models;
using VehicleEntity = VehiclesManagement.Persistence.Models.Vehicle;
using PersonEntity = VehiclesManagement.Persistence.Models.Person;

namespace VehiclesManagement.Persistence.Profiles.Vehicle
{
    public class VehicleProfile : Profile
    {
        public VehicleProfile()
        {
            CreateMap<VehicleType, VehicleTypeResponse>();
            CreateMap<PersonEntity, PersonResponse>();
            CreateMap<VehicleEntity, VehicleResponse>();
                //.ConstructUsing(v => new VehicleResponse(v.VehicleId, v.PersonId, v.VehicleTypeId, v.VehicleLicensePlate, v.Person.PersonName, v.VehicleType.VehicleTypeName))
                //.ForMember(dest => dest.VehicleTypeName, opt => opt.MapFrom(src => src.VehicleType.VehicleTypeName))
                //.ForMember(dest => dest.PersonName, opt => opt.MapFrom(src => src.Person.PersonName));
            CreateMap<AddVehicleRequest, VehicleEntity>()
                .ForMember(dest => dest.VehicleId, opt => opt.MapFrom(src => Guid.NewGuid()));
            CreateMap<UpdateVehicleRequest, VehicleEntity>()
                .ForMember(dest => dest.VehicleId, opt => opt.Ignore());
        }
    }
}
