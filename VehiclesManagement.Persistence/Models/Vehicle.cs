using System;
using System.Collections.Generic;

namespace VehiclesManagement.Persistence.Models;

public partial class Vehicle
{
    public Guid VehicleId { get; set; }

    public Guid? PersonId { get; set; }

    public Guid? VehicleTypeId { get; set; }

    public string? VehicleLicensePlate { get; set; }

    public Vehicle() { }

    public virtual Person? Person { get; set; }

    public virtual VehicleType? VehicleType { get; set; }
}
