using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Data.Models;

namespace VehiclesManagement.Business.Services
{
    public interface IPersonService
    {
        Task<PersonResponse> AddPerson(AddPersonRequest p);
        Task<PersonResponse> UpdatePerson(UpdatePersonRequest p);
        Task DeletePerson(Guid personId);
        Task<List<PersonResponse>> GetPersons();
        Task<PersonResponse> GetPersonById(Guid personId);
    }
}
