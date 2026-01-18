import { ChangeDetectorRef, Component, OnInit } from "@angular/core";
import { Vehicle } from "../models/vehicle/vehicle.model";
import { VehicleService } from "../services/vehicle.service";

@Component({
  selector: 'app-vehicle',
  templateUrl: './vehicle.component.html',
})

export class VehicleComponent implements OnInit {
  vehicle: Vehicle | undefined;

  constructor(private vehicleService: VehicleService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.vehicleService.getById("3A88EA83-4382-4137-8791-B28D84D44F38").subscribe(vehicle => {
      this.vehicle = vehicle;
      this.cdr.detectChanges();
    });
  }
}