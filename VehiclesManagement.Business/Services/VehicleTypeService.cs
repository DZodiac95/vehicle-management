using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Data.Models;

namespace VehiclesManagement.Business.Services
{
    public class VehicleTypeService : IVehicleTypeService
    {
        private readonly VehiclesManagementContext _context;
        private readonly IMapper _mapper;
        public VehicleTypeService(VehiclesManagementContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<VehicleTypeResponse>> GetAllVehicleTypes()
        {
            var types = await _context.VehicleTypes.ToListAsync();
            return _mapper.Map<List<VehicleTypeResponse>>(types);
        }
    }
}
