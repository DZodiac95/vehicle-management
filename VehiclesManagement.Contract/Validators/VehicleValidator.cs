using FluentValidation;
using VehiclesManagement.Contract.Requests.Vehicle;

namespace VehiclesManagement.Contract.Validators
{
    public class VehicleValidator : AbstractValidator<UpdateVehicleRequest>
    {
        public VehicleValidator()
        {
            RuleFor(vehicle => vehicle.vehicleLicensePlate)
                .NotEmpty()
                .NotNull();
        }
    }
}
