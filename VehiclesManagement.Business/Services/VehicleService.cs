using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using VehiclesManagement.Business.CustomExceptions;
using VehiclesManagement.Business.Helper;
using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Contract.Validators;
using VehiclesManagement.Persistence.Models;
using VehiclesManagement.Repository.Interfaces;

namespace VehiclesManagement.Business.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IMapper _mapper;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly IVehicleTypeRepository _vehicleTypeRepository;
        private readonly IPersonRepository _personRepository;
        public VehicleService(IMapper mapper, IVehicleRepository vehicleRepository, IVehicleTypeRepository vehicleTypeRepository, IPersonRepository personRepository)
        {
            _mapper = mapper;
            _vehicleRepository = vehicleRepository;
            _vehicleTypeRepository = vehicleTypeRepository;
            _personRepository = personRepository;
        }
        public async Task AddVehicle(AddVehicleRequest v)
        {
            var validator = new AddVehicleValidator();
            var result = validator.Validate(v);
            if (result.IsValid)
            {
                var vehicle = _mapper.Map<Vehicle>(v);
                await _vehicleRepository.AddAsync(vehicle);
                await _vehicleRepository.SaveChangesAsync();
            }
            else
            {
                ServiceHelper.HandlingException(result);
            }
            
        }

        public async Task UpdateVehicle(UpdateVehicleRequest v)
        {
            var validator = new UpdateVehicleValidator();
            var result = validator.Validate(v);
            if (result.IsValid) {
                var vehicle = await _vehicleRepository.GetByIdAsync(v.vehicleId) ?? throw new VehicleNotFoundException("Vehicle not found!");
                _mapper.Map(v, vehicle);
                _vehicleRepository.Update(vehicle);
                await _vehicleRepository.SaveChangesAsync();
            }
            else
            {
                ServiceHelper.HandlingException(result);
            }
        }

        public async Task DeleteVehicle(Guid vehicleId)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId) ?? throw new VehicleNotFoundException("Vehicle not found!");
            _vehicleRepository.Remove(vehicle);
            await _vehicleRepository.SaveChangesAsync();
        }

        public async Task<List<VehicleResponse>> GetVehicles()
        {
            var vehicles = await _vehicleRepository.GetAllAsync();
            var responses = _mapper.Map<List<VehicleResponse>>(vehicles);
            AddPersonAndVehicleTypeName(responses);
            return responses;
        }

        public async Task<VehicleResponse> GetVehicleById(Guid vehicleId)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId) ?? throw new VehicleNotFoundException("Vehicle not found!");
            return _mapper.Map<VehicleResponse>(vehicle);
        }

        public async Task<List<VehicleResponse>> SearchVehicles(string input)
        {
            var vehicles = await _vehicleRepository.GetAllAsync();
            if(!string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input))
            {
                vehicles = _vehicleRepository.SearchVehicles(input);
            }
            var responses = _mapper.Map<List<VehicleResponse>>(vehicles);
            AddPersonAndVehicleTypeName(responses);
            return responses;
        }

        //TODO: Refactor this to other approach instead of manually adding value like this.
        private void AddPersonAndVehicleTypeName(List<VehicleResponse> responses)
        {
            foreach (var response in responses)
            {
                response.VehicleTypeName = _vehicleTypeRepository.GetByIdAsync(response.VehicleTypeId.Value).GetAwaiter().GetResult().VehicleTypeName;
                response.PersonName = _personRepository.GetByIdAsync(response.PersonId.Value).GetAwaiter().GetResult().PersonName;
            }
        }
    }
}
