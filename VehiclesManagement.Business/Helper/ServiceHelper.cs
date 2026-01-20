using FluentValidation.Results;

namespace VehiclesManagement.Business.Helper
{
    public static class ServiceHelper
    {
        public static void HandlingException(ValidationResult result)
        {
            List<string> invalidFields = [];
            foreach (var failure in result.Errors)
            {
                invalidFields.Add(failure.ErrorMessage);
            }

            throw new InvalidDataException(string.Join(",", invalidFields));
        }
    }
}
