namespace VehiclesManagement.Contract.Requests.Vehicle
{
    public class AddVehicleRequest
    {
        public Guid personId {  get; set; }
        public Guid vehicleTypeId { get; set; }
        public string vehicleLicensePlate { get; set; }
    }
}
