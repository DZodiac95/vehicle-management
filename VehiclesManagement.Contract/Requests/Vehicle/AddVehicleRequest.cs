namespace VehiclesManagement.Contract.Requests.Vehicle
{
    public record AddVehicleRequest(Guid personId, Guid vehicleTypeId, string vehicleLicensePlate);
}
