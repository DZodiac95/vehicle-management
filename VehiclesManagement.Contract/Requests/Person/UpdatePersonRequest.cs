namespace VehiclesManagement.Contract.Requests.Person
{
    public record UpdatePersonRequest(
        Guid personId,
        string personName);
}
