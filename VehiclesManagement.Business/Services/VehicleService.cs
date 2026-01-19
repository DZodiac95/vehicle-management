using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Data.Models;

namespace VehiclesManagement.Business.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly VehiclesManagementContext _context;
        private readonly IMapper _mapper;
        public VehicleService(VehiclesManagementContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<VehicleResponse> AddVehicle(AddVehicleRequest v)
        {
            var vehicle = _mapper.Map<Vehicle>(v);
            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();
            return _mapper.Map<VehicleResponse>(vehicle);
        }

        public async Task<VehicleResponse> UpdateVehicle(UpdateVehicleRequest v)
        {
            var vehicle = await _context.Vehicles.FindAsync(v.vehicleId);
            if (vehicle is null)
                return null;
            _mapper.Map(v, vehicle);
            await _context.SaveChangesAsync();
            return _mapper.Map<VehicleResponse>(vehicle);
        }

        public async Task DeleteVehicle(Guid vehicleId)
        {
            var v = await _context.Vehicles.FindAsync(vehicleId);
            if (v != null)
            {
                _context.Vehicles.Remove(v);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<VehicleResponse>> GetVehicles()
        {
            var vehicles = await _context.Vehicles.ToListAsync();
            return _mapper.Map<List<VehicleResponse>>(vehicles);
        }

        public async Task<VehicleResponse> GetVehicleById(Guid vehicleId)
        {
            var vehicle = await _context.Vehicles.FindAsync(vehicleId);
            return _mapper.Map<VehicleResponse>(vehicle);
        }

        public async Task<List<VehicleResponse>> SearchVehicles(string input)
        {
            var vehicles = await _context.Vehicles.ToListAsync();
            if(!string.IsNullOrEmpty(input) && !string.IsNullOrWhiteSpace(input))
            {
                vehicles = vehicles.Where(v => v.VehicleLicensePlate.Contains(input)).ToList();
            }
                return _mapper.Map<List<VehicleResponse>>(vehicles);
        }

        
    }
}
