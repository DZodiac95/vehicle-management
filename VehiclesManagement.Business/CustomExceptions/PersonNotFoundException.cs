namespace VehiclesManagement.Business.CustomExceptions
{
    public class PersonNotFoundException : Exception
    {
        public PersonNotFoundException() { }
        public PersonNotFoundException(string message)
            : base(message) { }
    }
}
