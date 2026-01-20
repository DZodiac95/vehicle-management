using AutoMapper;
using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;
using PersonEntity = VehiclesManagement.Persistence.Models.Person;

namespace VehiclesManagement.Persistence.Profiles.Person
{
    public class PersonProfile : Profile
    {
        public PersonProfile()
        {
            CreateMap<PersonEntity, PersonResponse>();
            CreateMap<AddPersonRequest, PersonEntity>()
                .ForMember(dest => dest.PersonId, opt => opt.MapFrom(src => Guid.NewGuid()));
            CreateMap<UpdatePersonRequest, PersonEntity>()
                .ForMember(dest => dest.PersonId, opt => opt.Ignore());
        }
    }
}
