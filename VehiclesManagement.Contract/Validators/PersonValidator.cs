using FluentValidation;
using VehiclesManagement.Contract.Requests.Person;

namespace VehiclesManagement.Contract.Validators
{
    public class PersonValidator : AbstractValidator<UpdatePersonRequest>
    {
        public PersonValidator()
        {
            RuleFor(person => person.personName)
                .NotEmpty()
                .NotNull()
                .Must(name => !name.Any(char.IsNumber))
                .WithMessage("Person name must not contain number!");
        }
    }
}
