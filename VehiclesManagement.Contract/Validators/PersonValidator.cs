using FluentValidation;
using VehiclesManagement.Contract.Requests.Person;

namespace VehiclesManagement.Contract.Validators
{
    public class AddPersonValidator : AbstractValidator<AddPersonRequest>
    {
        public AddPersonValidator()
        {
            RuleFor(person => person.personName).ValidPersonName();
        }
    }

    public class UpdatePersonValidator : AbstractValidator<UpdatePersonRequest>
    {
        public UpdatePersonValidator()
        {
            RuleFor(person => person.personName).ValidPersonName();
        }
    }
}
