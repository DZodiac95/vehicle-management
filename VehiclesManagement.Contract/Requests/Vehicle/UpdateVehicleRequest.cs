namespace VehiclesManagement.Contract.Requests.Vehicle
{
    public record UpdateVehicleRequest(Guid vehicleId, Guid personId, Guid vehicleTypeId, string vehicleLicensePlate);
}
