namespace VehiclesManagement.Persistence.Models;

public partial class Person
{
    public Guid PersonId { get; set; }

    public string? PersonName { get; set; }

    public Person() { }

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
