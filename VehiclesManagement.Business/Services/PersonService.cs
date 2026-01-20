using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VehiclesManagement.Business.CustomExceptions;
using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Contract.Validators;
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
            var validator = new PersonValidator();
            var result = validator.Validate(p);
            if (result.IsValid)
            {
                var person = await _context.Persons.FindAsync(p.personId) ?? throw new NotFoundException("Person not found!");
                _mapper.Map(p, person);
                await _context.SaveChangesAsync();
                return _mapper.Map<PersonResponse>(person);
            }
            else
            {
                List<string> invalidFields = [];
                foreach (var failure in result.Errors)
                {
                    invalidFields.Add(failure.ErrorMessage);
                }

                throw new InvalidDataException(string.Join(",", invalidFields));
            }
        }

        public async Task DeletePerson(Guid personId)
        {
            var p = await _context.Persons.FindAsync(personId) ?? throw new NotFoundException("Person not found!");
            _context.Persons.Remove(p);
            await _context.SaveChangesAsync();
        }

        public async Task<List<PersonResponse>> GetPersons()
        {
            var persons = await _context.Persons.ToListAsync();
            return _mapper.Map<List<PersonResponse>>(persons);
        }

        public async Task<PersonResponse> GetPersonById(Guid personId)
        {
            var person = await _context.Persons.FindAsync(personId) ?? throw new NotFoundException("Person not found!");
            return _mapper.Map<PersonResponse>(person);
        }
    }
}
