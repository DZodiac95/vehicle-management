namespace VehiclesManagement.Contract.Requests.Vehicle
{
    public class UpdateVehicleRequest
    {
        public Guid vehicleId {  get; set; }
        public Guid personId { get; set; }
        public Guid vehicleTypeId { get; set; } 
        public string vehicleLicensePlate { get; set; }
    }
}
