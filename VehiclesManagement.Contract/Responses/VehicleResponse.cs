namespace VehiclesManagement.Contract.Responses
{
    public class VehicleResponse
    {
        public Guid VehicleId { get; set; }
        public Guid? PersonId { get; set; }
        public Guid? VehicleTypeId { get; set; }
        public string VehicleLicensePlate { get; set; }
        public string PersonName { get; set; }
        public string VehicleTypeName { get; set; }
    }
}
