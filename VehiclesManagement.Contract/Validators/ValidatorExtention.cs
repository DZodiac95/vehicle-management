using FluentValidation;

namespace VehiclesManagement.Contract.Validators
{
    public static class PersonNameValidatorExtention
    {
        public static IRuleBuilderOptions<T, string> ValidPersonName<T>(
        this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty()
                .NotNull()
                .Must(name => !name.Any(char.IsNumber))
                .WithMessage("Person name must not contain number!")
                .MaximumLength(100);
        }
    }

    public static class VehicleLicensePlateValidatorExtention
    {
        public static IRuleBuilderOptions<T, string> ValidVehicleLicensePlate<T>(
        this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty()
                .NotNull()
                .MaximumLength(50);
        }
    }
}
