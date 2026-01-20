namespace VehiclesManagement.Contract.Requests.Person
{
    public class UpdatePersonRequest
    {
        public Guid personId { get; set; }
        public string personName { get; set; }
    }
}
