using AutoMapper;
using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;
using PersonObject = VehiclesManagement.Data.Models.Person;

namespace VehiclesManagement.Data.Profiles.Person
{
    public class PersonProfile : Profile
    {
        public PersonProfile()
        {
            CreateMap<PersonObject, PersonResponse>();
            CreateMap<AddPersonRequest, PersonObject>()
                .ForMember(dest => dest.PersonId, opt => opt.MapFrom(src => Guid.NewGuid()));
            CreateMap<UpdatePersonRequest, PersonObject>()
                .ForMember(dest => dest.PersonId, opt => opt.Ignore());
        }
    }
}
