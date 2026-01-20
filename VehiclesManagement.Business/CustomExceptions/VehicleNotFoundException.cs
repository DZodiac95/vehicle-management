namespace VehiclesManagement.Business.CustomExceptions
{
    public class VehicleNotFoundException : Exception
    {
        public VehicleNotFoundException() { }
        public VehicleNotFoundException(string message)
            : base(message) { }
    }
}
