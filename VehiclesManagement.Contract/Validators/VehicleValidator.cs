using FluentValidation;
using VehiclesManagement.Contract.Requests.Vehicle;

namespace VehiclesManagement.Contract.Validators
{
    public class UpdateVehicleValidator : AbstractValidator<UpdateVehicleRequest>
    {
        public UpdateVehicleValidator()
        {
            RuleFor(vehicle => vehicle.vehicleLicensePlate).ValidVehicleLicensePlate();
        }
    }

    public class AddVehicleValidator : AbstractValidator<AddVehicleRequest>
    {
        public AddVehicleValidator()
        {
            RuleFor(vehicle => vehicle.vehicleLicensePlate).ValidVehicleLicensePlate();
        }
    }
}
