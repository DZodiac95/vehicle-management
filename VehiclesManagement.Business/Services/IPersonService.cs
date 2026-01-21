using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.Business.Services
{
    public interface IPersonService
    {
        Task AddPerson(AddPersonRequest p);
        Task UpdatePerson(UpdatePersonRequest p);
        Task DeletePerson(Guid personId);
        Task<List<PersonResponse>> GetPersons();
        Task<PersonResponse> GetPersonById(Guid personId);
        Task<List<PersonResponse>> SearchPerson(string input);
    }
}
