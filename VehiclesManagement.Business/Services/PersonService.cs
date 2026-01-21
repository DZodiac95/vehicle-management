using AutoMapper;
using FluentValidation;
using VehiclesManagement.Business.CustomExceptions;
using VehiclesManagement.Business.Helper;
using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Contract.Validators;
using VehiclesManagement.Persistence.Models;
using VehiclesManagement.Repository.Implementations;
using VehiclesManagement.Repository.Interfaces;

namespace VehiclesManagement.Business.Services
{
    public class PersonService : IPersonService
    {
        private readonly IMapper _mapper;
        private readonly IPersonRepository _personRepository;
        public PersonService(IMapper mapper, IPersonRepository personRepository) {
            _mapper = mapper;
            _personRepository = personRepository;
        }

        public async Task AddPerson(AddPersonRequest p)
        {
            var validator = new AddPersonValidator();
            var result = validator.Validate(p);
            if (result.IsValid)
            {
                var person = _mapper.Map<Person>(p);
                await _personRepository.AddAsync(person);
                await _personRepository.SaveChangesAsync();
            }
            else
            {
                ServiceHelper.HandlingException(result);
            }
        }

        public async Task UpdatePerson(UpdatePersonRequest p)
        {
            var validator = new UpdatePersonValidator();
            var result = validator.Validate(p);
            if (result.IsValid)
            {
                var person = await _personRepository.GetByIdAsync(p.personId) ?? throw new PersonNotFoundException("Person not found!");
                _mapper.Map(p, person);
                _personRepository.Update(person);
                await _personRepository.SaveChangesAsync();
            }
            else
            {
                ServiceHelper.HandlingException(result);
            }
        }

        public async Task DeletePerson(Guid personId)
        {
            var p = await _personRepository.GetByIdAsync(personId) ?? throw new PersonNotFoundException("Person not found!");
            _personRepository.Remove(p);
            await _personRepository.SaveChangesAsync();
            
        }

        public async Task<List<PersonResponse>> GetPersons()
        {
            var persons = await _personRepository.GetAllAsync();
            return _mapper.Map<List<PersonResponse>>(persons);
        }

        public async Task<PersonResponse> GetPersonById(Guid personId)
        {
            var person = await _personRepository.GetByIdAsync(personId) ?? throw new PersonNotFoundException("Person not found!");
            return _mapper.Map<PersonResponse>(person);
        }

        public async Task<List<PersonResponse>> SearchPerson(string name)
        {
            if (!string.IsNullOrEmpty(name) && !string.IsNullOrWhiteSpace(name))
            {
                var persons = _personRepository.SearchPerson(name);
                var responses = _mapper.Map<List<PersonResponse>>(persons);
                return responses;
            }

            return [];
        }
    }
}
