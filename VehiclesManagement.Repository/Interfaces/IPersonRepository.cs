using VehiclesManagement.Persistence.Models;

namespace VehiclesManagement.Repository.Interfaces
{
    public interface IPersonRepository : IRepository<Person>
    {
        List<Person> SearchPerson(string name);
    }
}
