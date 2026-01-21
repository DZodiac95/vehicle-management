using VehiclesManagement.Persistence.Models;
using VehiclesManagement.Repository.Interfaces;

namespace VehiclesManagement.Repository.Implementations
{
    public class PersonRepository : Repository<Person>, IPersonRepository
    {
        public PersonRepository(VehiclesManagementContext context) : base(context)
        {
        }

        public List<Person> SearchPerson(string name)
        {
            return _dbSet.Where(p => p.PersonName.Contains(name)).ToList();
        }
    }
}
