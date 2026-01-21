using FluentValidation;
using VehiclesManagement.Contract.Requests.Vehicle;

namespace VehiclesManagement.Contract.Validators
{
    public class UpdateVehicleValidator : AbstractValidator<UpdateVehicleRequest>
    {
        public UpdateVehicleValidator()
        {
            RuleFor(vehicle => vehicle.vehicleLicensePlate).ValidVehicleLicensePlate();
            RuleFor(vehicle => vehicle.vehicleTypeId).NotEmpty().NotNull();
            RuleFor(vehicle => vehicle.personId).NotEmpty().NotNull();
        }
    }

    public class AddVehicleValidator : AbstractValidator<AddVehicleRequest>
    {
        public AddVehicleValidator()
        {
            RuleFor(vehicle => vehicle.vehicleLicensePlate).ValidVehicleLicensePlate();
            RuleFor(vehicle => vehicle.vehicleTypeId).NotEmpty().NotNull();
            RuleFor(vehicle => vehicle.personId).NotEmpty().NotNull();
        }
    }
}
