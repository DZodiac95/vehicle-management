using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Data.Models;

namespace VehiclesManagement.Business.Services
{
    public class PersonService : IPersonService
    {
        private readonly VehiclesManagementContext _context;
        private readonly IMapper _mapper;
        public PersonService(VehiclesManagementContext context, IMapper mapper) { 
            _context = context;
            _mapper = mapper;
        }

        public async Task<PersonResponse> AddPerson(AddPersonRequest p)
        {
            var person = _mapper.Map<Person>(p);
            _context.Persons.Add(person);
            await _context.SaveChangesAsync();
            return _mapper.Map<PersonResponse>(person);
        }

        public async Task<PersonResponse> UpdatePerson(UpdatePersonRequest p)
        {
            var person = await _context.Persons.FindAsync(p.personId);
            if (person is null)
                return null;
            _mapper.Map(p, person);
            await _context.SaveChangesAsync();
            return _mapper.Map<PersonResponse>(person);
        }

        public async Task DeletePerson(Guid personId)
        {
            var p = await _context.Persons.FindAsync(personId);
            if (p != null) {
                _context.Persons.Remove(p);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<PersonResponse>> GetPersons()
        {
            var persons = await _context.Persons.ToListAsync();
            return _mapper.Map<List<PersonResponse>>(persons);
        }

        public async Task<PersonResponse> GetPersonById(Guid personId)
        {
            var person = await _context.Persons.FindAsync(personId);
            return _mapper.Map<PersonResponse>(person);
        }
    }
}
