using System;
using System.Collections.Generic;

namespace VehiclesManagement.Data.Models;

public partial class VehicleType
{
    public Guid VehicleTypeId { get; set; }

    public string? VehicleTypeName { get; set; }

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
